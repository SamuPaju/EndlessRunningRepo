using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using TMPro;

/// <summary>
/// Handles room list in lobby and also player list in rooms
/// </summary>
public class RoomList : MonoBehaviourPunCallbacks
{
    public GameObject roomPrefab;
    public GameObject playerPrefab;

    public Dictionary<string, GameObject> allRooms = new Dictionary<string, GameObject>();
    public Dictionary<int, GameObject> allPlayers = new Dictionary<int, GameObject>();

    public Transform roomListContent;
    public Transform playerListContent;

    /// <summary>
    /// Update player list when joining to a room
    /// </summary>
    public override void OnJoinedRoom()
    {
        UpdatePlayerList();
    }
    /// <summary>
    /// Update a player list when someone joins
    /// </summary>
    /// <param name="newPlayer"></param>
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        UpdatePlayerList();
    }
    /// <summary>
    /// Update player list when someone leaves
    /// </summary>
    /// <param name="otherPlayer"></param>
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdatePlayerList();
    }

    /// <summary>
    /// Updates player list in room
    /// </summary>
    private void UpdatePlayerList()
    {
        Player[] players = PhotonNetwork.PlayerList;

        // Add new players
        foreach (Player p in players)
        {
            // If player already exists do nothing
            if (allPlayers.ContainsKey(p.ActorNumber))
                continue;

            GameObject player = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity, playerListContent);
            player.GetComponent<TMP_Text>().text = p.NickName;

            allPlayers.Add(p.ActorNumber, player);
        }

        // Remove players that have left
        List<int> toRemove = new List<int>();   // This is needed because dictionary can't be edited while going trhough it
        foreach (int actorNumber in allPlayers.Keys)
        {
            if (PhotonNetwork.CurrentRoom.GetPlayer(actorNumber) == null)
            {
                toRemove.Add(actorNumber);
            }
        }

        // Here do the removing
        foreach (int actorNumber in toRemove)
        {
            Destroy(allPlayers[actorNumber]);
            allPlayers.Remove(actorNumber);
        }
    }

    /// <summary>
    /// Handles room list changing
    /// </summary>
    /// <param name="roomList"></param>
    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        foreach (RoomInfo roomInfo in roomList)
        {
            // If room was removed or something happened
            if (roomInfo.RemovedFromList || !roomInfo.IsOpen || !roomInfo.IsVisible || roomInfo.PlayerCount < 1)
            {
                if (allRooms.ContainsKey(roomInfo.Name))
                {
                    Destroy(allRooms[roomInfo.Name]);
                    allRooms.Remove(roomInfo.Name);
                }

                continue;
            }

            // If already exists do nothing
            if (allRooms.ContainsKey(roomInfo.Name))
                continue;

            // Create new room button
            GameObject room = Instantiate(roomPrefab, Vector3.zero, Quaternion.identity, roomListContent);
            room.GetComponent<Room>().roomName.text = roomInfo.Name;

            allRooms.Add(roomInfo.Name, room);
        }
    }
}
