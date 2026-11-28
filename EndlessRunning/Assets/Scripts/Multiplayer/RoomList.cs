using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using TMPro;
using System.Linq;

public class RoomList : MonoBehaviourPunCallbacks
{
    public GameObject roomPrefab;
    public GameObject playerPrefab;

    public Dictionary<string, GameObject> allRooms = new Dictionary<string, GameObject>();
    public Dictionary<int, GameObject> allPlayers = new Dictionary<int, GameObject>();

    public Transform roomListContent;
    public Transform playerListContent;

    public override void OnJoinedRoom()
    {
        UpdatePlayerList();
    }
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        UpdatePlayerList();
    }
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdatePlayerList();
    }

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

        foreach (int actorNumber in toRemove)
        {
            Destroy(allPlayers[actorNumber]);
            allPlayers.Remove(actorNumber);
        }
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        foreach (RoomInfo roomInfo in roomList)
        {
            // If room was removed or something happened
            if (roomInfo.RemovedFromList)
            {
                if (allRooms.ContainsKey(roomInfo.Name))
                {
                    Destroy(allRooms[roomInfo.Name]);
                    allRooms.Remove(roomInfo.Name);
                }

                continue;
            }
            if (!roomInfo.IsOpen || !roomInfo.IsVisible || roomInfo.PlayerCount < 1)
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
