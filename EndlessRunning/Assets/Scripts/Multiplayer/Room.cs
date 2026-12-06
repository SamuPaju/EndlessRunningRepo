using TMPro;
using UnityEngine;

/// <summary>
/// Used to set correct name for the room list room button
/// </summary>
public class Room : MonoBehaviour
{
    public TMP_Text roomName;

    /// <summary>
    /// Set to UI button that joins the player to a room which name is written on it
    /// </summary>
    public void JoinRoom()
    {
        GameObject.Find("Canvas").GetComponent<MultiplayerMenu>().JoinRoomInList(roomName.text);
    }
}
