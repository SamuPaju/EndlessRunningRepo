using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    [Header("Volume")]
    [Range(0, 1)]
    public float masterVolume = 1;
    [Range(0, 1)]
    public float musicVolume = 1;
    [Range(0, 1)]
    public float SFXVolume = 1;
    [Range(0, 1)]
    public float UIVolume = 1;

    Bus masterBus;
    Bus musicBus;
    Bus SFXBus;
    Bus UIBus;

    List<EventInstance> eventInstances;

    EventInstance musicEventInstance;
    EventReference currentMusic;
    AreaMusic currentArea;

    public static AudioManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        eventInstances = new List<EventInstance>();

        masterBus = RuntimeManager.GetBus("bus:/");
        musicBus = RuntimeManager.GetBus("bus:/Music");
        SFXBus = RuntimeManager.GetBus("bus:/SFX");
        UIBus = RuntimeManager.GetBus("bus:/UI");
    }

    private void Start()
    {
        InitializeMusic(FMODEvents.Instance.menuMusic);
    }

    private void Update()
    {
        masterBus.setVolume(masterVolume);
        musicBus.setVolume(musicVolume);
        SFXBus.setVolume(SFXVolume);
        UIBus.setVolume(UIVolume);
    }


    void InitializeMusic(EventReference musicEventReference)
    {
        currentMusic = musicEventReference;
        PlayMusic();
    }

    public void ChangeMusic(EventReference newMusic)
    {
        if (currentMusic.Equals(newMusic) && musicEventInstance.isValid())
            return;

        StopMusic();

        currentMusic = newMusic;

        PlayMusic();
    }

    public void PlayMusic()
    {
        if (musicEventInstance.isValid())
            return;

        musicEventInstance = RuntimeManager.CreateInstance(currentMusic);

        // Check if there are parameters and set right parameter if is
        if (HasParam(currentMusic))
            SetMusicArea(currentArea);

        musicEventInstance.start();
    }

    public void StopMusic()
    {
        if (!musicEventInstance.isValid()) 
            return;

        musicEventInstance.stop(STOP_MODE.ALLOWFADEOUT);
        musicEventInstance.release();

        musicEventInstance.clearHandle();
    }

    /// <summary>
    /// Be aware that this might break stuff if the current music track doesn't have the parameter
    /// </summary>
    /// <param name="area"></param>
    public void SetMusicArea(AreaMusic area)
    {
        if (!musicEventInstance.isValid())
            return;

        musicEventInstance.setParameterByName("area", (float) area);
        currentArea = area;
    }


    public void PlayOneShot(EventReference sound, Vector3 worldPos)
    {
        RuntimeManager.PlayOneShot(sound, worldPos);
    }

    public EventInstance CreateEventInstance(EventReference eventReference)
    {
        EventInstance eventInstance = RuntimeManager.CreateInstance(eventReference);
        eventInstances.Add(eventInstance);
        return eventInstance;
    }

    /// <summary>
    /// Check if given music reference has any parameters
    /// </summary>
    /// <param name="reference"></param>
    /// <returns>Result</returns>
    bool HasParam(EventReference reference)
    {
        EventDescription eventDescription = RuntimeManager.GetEventDescription(currentMusic);
        eventDescription.getParameterDescriptionCount(out int count);

        if (count <= 0)
            return false;
        else
            return true;
    }

    public void SaveAudioVolumes()
    {
        SaveSystem.Instance.SaveAudio(new float[] { masterVolume, musicVolume, SFXVolume, UIVolume});
    }
    public void SetAudioVolumes(float[] audioVolumes)
    {
        if (audioVolumes.Length != 4)
            return;

        masterVolume = audioVolumes[0];
        musicVolume = audioVolumes[1];
        SFXVolume = audioVolumes[2];
        UIVolume = audioVolumes[3];
    }

    void CleanUp()
    {
        if (eventInstances != null)
        {
            foreach (EventInstance eventInstance in eventInstances)
            {
                eventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
                eventInstance.release();
            }

            eventInstances.Clear();
        }
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        StopMusic();
        CleanUp();

        Instance = null;
    }
}
