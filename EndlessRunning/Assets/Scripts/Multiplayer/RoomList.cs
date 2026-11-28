using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using TMPro;
using System;

public class RoomList : MonoBehaviourPunCallbacks
{
    [Tooltip("Wether this script shoud handle room list behavior or player list behavior. \ntrue = room list behavior")]
    public bool roomListFlag = true;

    public GameObject roomPrefab;
    public GameObject playerPrefab;

    public GameObject[] allRooms; // Make sure to set to 1 in inspector so there will not be an error
    public GameObject[] allPlayers; // Make sure to set to 1 in inspector so there will not be an error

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

    private void UpdatePlayerList()
    {
        // Empty old list
        for (int i = 0; i < allPlayers.Length; i++)
        {
            if (allPlayers[i] != null) Destroy(allPlayers[i]);
        }

        allPlayers = new GameObject[PhotonNetwork.PlayerList.Length];

        // Fill the list
        for (int i = 0; i < allPlayers.Length; i++)
        {
            GameObject player = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity, playerListContent);
            player.GetComponent<TMP_Text>().text = PhotonNetwork.PlayerList[i].NickName;

            allPlayers[i] = player;
        }
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        // Empty old list
        for (int i = 0; i < allRooms.Length; i++)
        {          
            if (allRooms[i] != null) Destroy(allRooms[i]);
        }

        allRooms = new GameObject[roomList.Count];

        // Fill the list
        for (int i = 0; i< roomList.Count; i++)
        {
            if (roomList[i].IsOpen && roomList[i].IsVisible && roomList[i].PlayerCount >= 1)
            {    
                GameObject room = Instantiate(roomPrefab, Vector3.zero, Quaternion.identity, roomListContent);
                room.GetComponent<Room>().roomName.text = roomList[i].Name;

                allRooms[i] = room;
            }
        }
    }
}
