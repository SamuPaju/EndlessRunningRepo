using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using Photon.Realtime;

public class MultiplayerMenu : MonoBehaviourPunCallbacks
{

    [SerializeField] GameObject usernameSelectionScreen;
    [SerializeField] GameObject roomSelectScreen;
    [SerializeField] GameObject waitRoomScreen;

    [SerializeField] TMP_Text usernameText;

    private void Start()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.ConnectUsingSettings();
    }
    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby();
    }


    public void CreateRoom(TMP_InputField input)
    {
        // If name is invalid don't do anything
        if (input == null || input.text.Trim() == "")
            return;

        string roomName = input.text.Trim();


        PhotonNetwork.CreateRoom(roomName, new RoomOptions() {MaxPlayers = 20, IsVisible = true, IsOpen = true}, TypedLobby.Default, null);
    }

    public void JoinRoom(TMP_InputField input)
    {
        // If name is invalid don't do anything
        if (input == null || input.text.Trim() == "")
            return;

        string roomName = input.text.Trim();

        PhotonNetwork.JoinRoom(roomName);

        /// Maybe get rid of this and just have them shown on a list
    }

    public void JoinRoomInList(string roomName)
    {
        PhotonNetwork.JoinRoom(roomName);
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
    }


    /// <summary>
    /// Go back to main menu
    /// </summary>
    public void GoBackToMenu()
    {
        SceneManager.LoadScene(0);
        //AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }
    /// <summary>
    /// Get out of room
    /// </summary>
    public void GoBackToRoomSelect()
    {        
        PhotonNetwork.LeaveRoom();

        roomSelectScreen.SetActive(true);
        waitRoomScreen.SetActive(false);

        //AudioManager.Instance.PlayOneShot(FMODEvents.Instance.buttonClick, Camera.main.transform.position);
    }
    public void StartGame()
    {
        if (!PhotonNetwork.IsMasterClient)
            return;

        PhotonNetwork.CurrentRoom.IsOpen = false;
        PhotonNetwork.LoadLevel("EndlessMulti");

        /// Maybe make it so that if player is not the master client make the button inactive
    }
}
