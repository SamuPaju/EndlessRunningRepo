using Photon.Pun;
using Photon.Realtime;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MultiplayerSyncer : MonoBehaviourPunCallbacks
{
    List<PlayerInfo> players;
    List<TMP_Text> textBoxes;

    public Transform leaderboardContainer;
    public Transform finalLeaderboardContainer;
    public GameObject playerScoreTextPrefab;
    public GameObject waitText;

    int playersAtStart;
    List<PlayerInfo> finalScores = new List<PlayerInfo>();
    bool finalLeaderboardIsShown = false;

    /// <summary>
    /// This sends the score to current rooms custom properties
    /// </summary>
    /// <returns></returns>
    IEnumerator Start()
    {
        InitializeStuff();

        // Get new score constantly
        while (true)
        {
            // Update the score this often
            yield return new WaitForSeconds(0.3f);

            if (!PhotonNetwork.InRoom)
                continue;

            // Get needed info for custom properties
            int score = GameManager.Instance.CalculateScore();
            string key = "Score_" + PhotonNetwork.LocalPlayer.ActorNumber;

            // If player is dead just return their final score
            if (GameManager.Instance.gameOver)
            {
                foreach (PlayerInfo PI in finalScores)
                {
                    if (PI.actorNumber == PhotonNetwork.LocalPlayer.ActorNumber)
                    {
                        // Make the data right format and send it
                        ExitGames.Client.Photon.Hashtable finalProperties = 
                            new ExitGames.Client.Photon.Hashtable { { key, PI.score } };
                        PhotonNetwork.CurrentRoom.SetCustomProperties(finalProperties);
                    }
                }
                continue;
            }

            // Make the data right format and send it
            ExitGames.Client.Photon.Hashtable properties = new ExitGames.Client.Photon.Hashtable { {  key, score }  };
            PhotonNetwork.CurrentRoom.SetCustomProperties(properties);

            UpdateLeaderBoard();
        }
    }

    void InitializeStuff()
    {
        players = new List<PlayerInfo>();
        textBoxes = new List<TMP_Text>();
        playersAtStart = PhotonNetwork.PlayerList.Length;

        // Need to get a copy of the list incase someone quits in the middle of the game.
        Player[] photonPlayerList = PhotonNetwork.PlayerList;

        for (int i = 0; i < photonPlayerList.Length; i++)
        {
            Player p = photonPlayerList[i];

            players.Add(new PlayerInfo(p.NickName, p.ActorNumber));

            GameObject text = Instantiate(playerScoreTextPrefab, Vector3.zero, Quaternion.identity, leaderboardContainer);

            textBoxes.Add(text.GetComponent<TMP_Text>());
            textBoxes[i].text = $"{p.NickName}: 0";
        }
    }

    /// <summary>
    /// Update the mid game always running leaderboard
    /// </summary>
    public void UpdateLeaderBoard()
    {
        // Need to get a copy of the list incase someone quits in the middle of the game.
        Player[] photonPlayerList = PhotonNetwork.PlayerList;

        for (int i = 0; i < photonPlayerList.Length; i++)
        {
            Player player = photonPlayerList[i];

            // Get player specific key
            string key = "Score_" + player.ActorNumber;
            
            // Check the key and if it works get the score
            if (PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey(key))
            {
                int score = (int)PhotonNetwork.CurrentRoom.CustomProperties[key];

                players[i].playerName = player.NickName;
                players[i].score = score;
            }
        }

        // Order the leaderboard data right
        players.Sort();
        players.Reverse();

        for (int i = 0; i < players.Count; i++) // Use players list to avoid errors
        {
            textBoxes[i].text = $"{players[i].playerName}: {players[i].score}";
        }
    }

    /// <summary>
    /// When player dies collect their final score
    /// </summary>
    public void PlayerDie()
    {
        // Don't add same person twice
        foreach (PlayerInfo p in finalScores)
            if (p.actorNumber == PhotonNetwork.LocalPlayer.ActorNumber)
                return;

        // Get needed info for custom properties
        int score = GameManager.Instance.CalculateScore();
        string key = "FinalScore_" + PhotonNetwork.LocalPlayer.ActorNumber;

        // Make the data right format and send it
        ExitGames.Client.Photon.Hashtable properties = new ExitGames.Client.Photon.Hashtable { { key, score } };
        PhotonNetwork.LocalPlayer.SetCustomProperties(properties);

        finalScores.Add(new PlayerInfo(PhotonNetwork.LocalPlayer.NickName, PhotonNetwork.LocalPlayer.ActorNumber, score));
        // Check if all players are dead
        if (finalScores.Count >= playersAtStart && !finalLeaderboardIsShown)
            FinalLeaderBoard();
    }

    /// <summary>
    /// Once every player is done show the final leaderboard
    /// </summary>
    void FinalLeaderBoard()
    {
        finalLeaderboardIsShown = true;
        waitText.SetActive(false);

        // Handle list
        finalScores.Sort();
        finalScores.Reverse();

        // Build leaderboard
        for (int i = 0; i < finalScores.Count; i++)
        {
            PlayerInfo p = finalScores[i];
            
            GameObject text = Instantiate(playerScoreTextPrefab, Vector3.zero, Quaternion.identity, finalLeaderboardContainer);

            text.GetComponent<TMP_Text>().text = $"{p.playerName}: {p.score}";
        }
    }

    /// <summary>
    /// This is needed to be able to sort the players in leaderboard by score.
    /// *This needs to be a class not a struct*
    /// Needs to inherit IComparable for list sort to be able to sort this class types
    /// </summary>
    public class PlayerInfo : IComparable<PlayerInfo>
    {
        public string playerName;
        public int score;
        public int actorNumber;

        public PlayerInfo(string name, int actorNumber, int initialScore = 0)
        {
            playerName = name;
            this.actorNumber = actorNumber;
            score = initialScore;
        }

        // These are here just in case I need to compare them one on one
        public static bool operator <(PlayerInfo left, PlayerInfo right)
        {
            return left.score < right.score;
        }
        public static bool operator >(PlayerInfo left, PlayerInfo right)
        {
            return left.score > right.score;
        }

        // This is needed to make different list types be able to use the sort method
        public int CompareTo(PlayerInfo other)
        {
            return score.CompareTo(other.score);
        }
    }

    /// <summary>
    /// Catch final scores
    /// </summary>
    public override void OnPlayerPropertiesUpdate(Player targetPlayer, ExitGames.Client.Photon.Hashtable changedProps)
    {
        string key = "FinalScore_" + targetPlayer.ActorNumber;

        if (changedProps.ContainsKey(key))
        {
            int score = (int)changedProps[key];

            // Don't add same data twice
            foreach (PlayerInfo p in finalScores)
                if (p.actorNumber == targetPlayer.ActorNumber)
                    return;

            finalScores.Add(new PlayerInfo(targetPlayer.NickName, targetPlayer.ActorNumber, score));

            // Check if all players are dead
            if (finalScores.Count >= playersAtStart && !finalLeaderboardIsShown)
                FinalLeaderBoard();
        }
    }

    /// <summary>
    /// Somehow try to save the game (from erroring or just looking weird) if someone quits mid game?
    /// </summary>
    /// <param name="otherPlayer"></param>
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        PlayerInfo leaver = new PlayerInfo("", 0);

        foreach (PlayerInfo p in players)
        {
            if (otherPlayer.ActorNumber == p.actorNumber)   /// Multiple people can have same name *fix later if you want or remember*
                leaver = p;
        }

        if (leaver.playerName == "")
            return;

        int index = players.IndexOf(leaver);

        // Remove quitter from updating cycle and try placing them visually in last place
        PlayerInfo playerItem = players[index];
        players.RemoveAt(index);
        textBoxes[textBoxes.Count - 1].text = $"{playerItem.playerName}: {playerItem.score}";
        textBoxes.RemoveAt(textBoxes.Count - 1);

        UpdateLeaderBoard();

        // Check if leavers final score is added and if not add it
        foreach (PlayerInfo p in finalScores)
            if (p.actorNumber == leaver.actorNumber)
                return;
        finalScores.Add(playerItem);
    }


    #region Room Leaving
    /// <summary>
    /// Is called when player wants to leave from multiplayer game
    /// </summary>
    public void LeaveGame()
    {
        if (PhotonNetwork.InRoom)
        {
            /* This was in the end useless cause if master dies first they can stop the whole game .
             * So better to just keep it everyone leaves when they want.
            // If master client calls this make everyone leave the room
            if (PhotonNetwork.IsMasterClient)
                photonView.RPC("EmptyRoom", RpcTarget.All);
            // Otherwise just make the single person leave
            else*/
            PhotonNetwork.LeaveRoom();
        }
    }

    /// <summary>
    /// This is probably useless now but it was intended to be used to get all player out simultaniously
    /// </summary>
    [PunRPC]
    void EmptyRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

    public override void OnLeftRoom()
    {
        GameManager.Instance.ReturnMainMenu();
    }
    #endregion
}
