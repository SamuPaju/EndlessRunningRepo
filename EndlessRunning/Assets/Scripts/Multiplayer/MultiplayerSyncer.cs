using UnityEngine;
using Photon.Pun;
using System.Collections;

public class MultiplayerSyncer : MonoBehaviourPun
{
    
    /// <summary>
    /// This sends the score to current rooms custom properties
    /// </summary>
    /// <returns></returns>
    IEnumerator Start()
    {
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
        }
    }

    public void UpdateLeaderBoard()
    {
        foreach (var player in PhotonNetwork.PlayerList)
        {
            // Get player specific key
            string key = "Score_" + player.ActorNumber;
            
            // Check the key and if it works get the score
            if (PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey(key))
            {
                int score = (int)PhotonNetwork.CurrentRoom.CustomProperties[key];

                Debug.Log(player.NickName + ": " + score);
            }
        }

        // Make a function that updates the leaderboeard
    }
}
