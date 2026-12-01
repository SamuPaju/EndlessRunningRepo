using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UI;

public class MultiplayerMenu : MonoBehaviourPunCallbacks
{

    [SerializeField] GameObject usernameSelectionScreen;
    [SerializeField] GameObject roomSelectScreen;
    [SerializeField] GameObject waitRoomScreen;

    [SerializeField] TMP_Text usernameText;
    [SerializeField] Button startGameButton;

    private void Start()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.ConnectUsingSettings();
    }
    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby();
    }

    private void Update()
    {
        // Only master client can start the game
        if (PhotonNetwork.IsMasterClient)
            startGameButton.interactable = true;
        else startGameButton.interactable = false;
    }


    public void CreateRoom(TMP_InputField input)
    {
        // If name is invalid don't do anything
        if (input == null || input.text.Trim() == "")
            return;

        string roomName = input.text.Trim();
        input.text = "";

        PhotonNetwork.CreateRoom(roomName, new RoomOptions() {MaxPlayers = 20, IsVisible = true, IsOpen = true}, TypedLobby.Default, null);
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }

    public void JoinRoom(TMP_InputField input)
    {
        // If name is invalid don't do anything
        if (input == null || input.text.Trim() == "")
            return;

        string roomName = input.text.Trim();
        input.text = "";

        PhotonNetwork.JoinRoom(roomName);

        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }

    public void JoinRoomInList(string roomName)
    {
        PhotonNetwork.JoinRoom(roomName);
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }

    public override void OnJoinedRoom()
    {
        roomSelectScreen.SetActive(false);
        waitRoomScreen.SetActive(true);
    }


    /// <summary>
    /// After user enters a username close this screen and open room select screen
    /// </summary>
    /// <param name="input">Username input field</param>
    public void CloseNameSelectionScreen(TMP_InputField input)
    {
        if (input == null || input.text.Trim() == "")
            return;

        string username = input.text.Trim();

        PhotonNetwork.NickName = username;
        usernameText.text = username;

        usernameSelectionScreen.SetActive(false);
        roomSelectScreen.SetActive(true);
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }


    /// <summary>
    /// Go back to main menu
    /// </summary>
    public void GoBackToMenu()
    {
        SceneManager.LoadScene(0);
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }
    /// <summary>
    /// Get out of room
    /// </summary>
    public void GoBackToRoomSelect()
    {        
        PhotonNetwork.LeaveRoom();

        roomSelectScreen.SetActive(true);
        waitRoomScreen.SetActive(false);

        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }
    public void StartGame()
    {
        if (!PhotonNetwork.IsMasterClient)
            return;

        PhotonNetwork.CurrentRoom.IsOpen = false;
        PhotonNetwork.LoadLevel("EndlessMulti");
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }
}
