using UnityEngine;
using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using System;
using Photon.Realtime;
using TMPro;

public class MultiplayerSyncer : MonoBehaviourPunCallbacks
{
    List<PlayerInfo> players;
    List<TMP_Text> textBoxes;

    public Transform leaderboardContainer;
    public Transform finalLeaderboardContainer;
    public GameObject playerScoreTextPrefab;

    List<PlayerInfo> finalScores = new List<PlayerInfo>();
    List<TMP_Text> finalTextBoxes;

    // Kun pelaaja kuolee lisätään se tänne listaan ja kun
    // tämä lista ja pelin alussa olleiden pelaajien määrä ovat samat
    // kaikki pelaajat näyttävät lopullisen leaderboardin.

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
            yield return new WaitForSeconds(0.5f);

            if (!PhotonNetwork.InRoom)
                continue;

            // Get needed info for custom properties
            int score = GameManager.Instance.CalculateScore();
            string key = "Score_" + PhotonNetwork.LocalPlayer.ActorNumber;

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

        // Need to get a copy of the list incase someone quits in the middle of the game.
        var photonPlayerList = PhotonNetwork.PlayerList;

        for (int i = 0; i < photonPlayerList.Length; i++)
        {
            Player p = photonPlayerList[i];

            players.Add(new PlayerInfo(p.NickName));

            GameObject text = Instantiate(playerScoreTextPrefab, Vector3.zero, Quaternion.identity, leaderboardContainer);

            textBoxes.Add(text.GetComponent<TMP_Text>());
            textBoxes[i].text = $"{p.NickName}: 0";
        }
    }

    public void UpdateLeaderBoard()
    {
        // Need to get a copy of the list incase someone quits in the middle of the game.
        var photonPlayerList = PhotonNetwork.PlayerList;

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

    public void PlayerLose()
    {
        // Ota tämän pelaajan viimeinen score talteen

        //// Get needed info for custom properties
        //int score = GameManager.Instance.CalculateScore();
        //string key = "FinalScore_" + PhotonNetwork.LocalPlayer.ActorNumber;

        //// Make the data right format and send it
        //ExitGames.Client.Photon.Hashtable properties = new ExitGames.Client.Photon.Hashtable { { key, score } };
        //PhotonNetwork.CurrentRoom.SetCustomProperties(properties);

        // Ota OnValueChanged jutussa tai vastaavassa tieto muiden pelaajien kuolemista ja lisää
        //  niiden lopulliset scoret listaan.
        // Kun elkuperäinen pelaaja määrä ja listan koko kohtaavat lisää arvot loppu ruutuun
    }

    /// <summary>
    /// This is needed to be able to sort the players in leaderboard by score.
    /// *This needs to be a class not a struct*
    /// </summary>
    public class PlayerInfo : IComparable<PlayerInfo>
    {
        public string playerName;
        public int score;

        public PlayerInfo(string name, int initialScore = 0)
        {
            playerName = name;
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

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        PlayerInfo leaver = new PlayerInfo("");

        foreach (PlayerInfo p in players)
        {
            if (otherPlayer.NickName == p.playerName)   /// Multiple people can have same name *fix later if you want or remember*
                leaver = p;
        }

        if (leaver.playerName == "")
            return;

        int index = players.IndexOf(leaver);

        // Remove quitter from updating cycle and try placing them visually in last place
        PlayerInfo playerItem = players[index];
        players.RemoveAt(index);
        textBoxes[textBoxes.Count - 1].text = $"{playerItem.playerName}: {playerItem.score}";

        UpdateLeaderBoard();
    }
}
