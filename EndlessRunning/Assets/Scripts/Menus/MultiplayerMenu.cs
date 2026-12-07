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

        if (!PhotonNetwork.IsConnected)
            PhotonNetwork.ConnectUsingSettings();

        // If player has a username already just place it back
        if (!string.IsNullOrWhiteSpace(PhotonNetwork.LocalPlayer.NickName))
            CloseNameSelectionScreen(PhotonNetwork.LocalPlayer.NickName);

        AudioManager.Instance.ChangeMusic(FMODEvents.Instance.menuMusic);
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

    /// <summary>
    /// Used with creating a room by input field way
    /// </summary>
    /// <param name="input"></param>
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

    /// <summary>
    /// Used with joining by the input field way
    /// </summary>
    /// <param name="input"></param>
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

    /// <summary>
    /// Is called from Room script that is connected to room button in RoomList
    /// </summary>
    /// <param name="roomName"></param>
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
    /// Used to close name selection screen with just a string value
    /// </summary>
    /// <param name="username">For this you need to be sure this isn't null or some otherway invalid</param>
    void CloseNameSelectionScreen(string username)
    {
        PhotonNetwork.NickName = username;
        usernameText.text = username;

        usernameSelectionScreen.SetActive(false);
        roomSelectScreen.SetActive(true);
    }


    /// <summary>
    /// Lose connection and go back to main menu
    /// </summary>
    public void GoBackToMenu()
    {
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);

        PhotonNetwork.LocalPlayer.NickName = string.Empty;
        if (PhotonNetwork.IsConnected)
            PhotonNetwork.Disconnect();
        else
            SceneManager.LoadScene(0);
    }
    public override void OnDisconnected(DisconnectCause cause) => SceneManager.LoadScene(0); // Once disconnected go to main menu

    /// <summary>
    /// Get out of room and back to room select screen
    /// </summary>
    public void GoBackToRoomSelect()
    {        
        PhotonNetwork.LeaveRoom();

        roomSelectScreen.SetActive(true);
        waitRoomScreen.SetActive(false);

        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }

    /// <summary>
    /// Start multiplayer match
    /// </summary>
    public void StartGame()
    {
        // Only master client can start game
        if (!PhotonNetwork.IsMasterClient)
            return;

        PhotonNetwork.CurrentRoom.IsOpen = false;   // Don't allow more people to join
        PhotonNetwork.LoadLevel("EndlessMulti");
        AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }
}
