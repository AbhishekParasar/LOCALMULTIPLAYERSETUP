using UnityEngine;
using TMPro;

public class GameUIManager : MonoBehaviour
{
    public TMP_Text playerListText;
    public TMP_Text totalPlayersText;
    public TMP_Text statusText;

    void Update()
    {
        if (NetworkManager.Instance != null)
        {
            // Players List
            playerListText.text =
                "Players:\n👤 " +
                NetworkManager.Instance.playersData
                .Replace(",", "\n👤 ");

            // Total Players
            totalPlayersText.text =
                "Total Players : " +
                NetworkManager.Instance.totalPlayers;

            // Match Found
            if (NetworkManager.Instance.totalPlayers == "2")
            {
                statusText.text = "MATCH FOUND";
            }
            else
            {
                statusText.text =
                    "WAITING FOR PLAYERS...";
            }
        }
    }
}