
using TMPro;
using Fusion;
using UnityEngine;
using UnityEngine.InputSystem;

public class Scoreboard : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreboardText;
    [SerializeField] private GameObject scoreboardPanel;

    private void Update()
    {
        if (scoreboardPanel == null) return;

        bool showScoreboard = Keyboard.current != null && Keyboard.current.tabKey.isPressed;
        scoreboardPanel.SetActive(showScoreboard);

        if (!showScoreboard || scoreboardText == null) return;

        PhotonManager photonManager = PhotonManager.Instance;

        if (photonManager == null || photonManager.runner == null) return;

        PlayerMovement[] playerMovements = FindObjectsByType<PlayerMovement>(FindObjectsSortMode.None);

        string scoreboard = "PLAYER | TEAM | KILLS\n";

        foreach (PlayerRef player in photonManager.runner.ActivePlayers)
        {
            int playerNumber = photonManager.GetPlayerNumber(player);

            foreach (PlayerMovement playerMovement in playerMovements)
            {
                if (playerMovement.Object == null || !playerMovement.Object.IsValid) continue;

                if (playerMovement.Object.InputAuthority == player)
                {
                    int playerTeam = playerNumber % 2 != 0 ? 1 : 2;

                    scoreboard += $"PLAYER {playerNumber} | TEAM {playerTeam} | {playerMovement.ReadKills()}\n";
                    break;
                }
            }
        }

        scoreboardText.text = scoreboard;
    }
}
