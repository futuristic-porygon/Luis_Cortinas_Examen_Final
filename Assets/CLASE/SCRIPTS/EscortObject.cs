
using System.Collections.Generic;
using Fusion;
using TMPro;
using UnityEngine;

public class EscortObject : NetworkBehaviour
{
    [Networked] private NetworkBool gameFinished { get; set; }
    [Networked] private NetworkBool resultsSent { get; set; }
    [Networked] private int winner { get; set; }

  
    private float moveSpeed = 2f;
    private float targetDistance = 0.2f;
    [SerializeField] private Transform playerOneTarget;
    [SerializeField] private Transform playerTwoTarget;
    [SerializeField] private TextMeshProUGUI winText;

    private int displayedWinner = -1;
    private Collider detectionCollider;

    private HashSet<PlayerRef> teamOnePlayers = new HashSet<PlayerRef>();
    private HashSet<PlayerRef> teamTwoPlayers = new HashSet<PlayerRef>();

    private void Awake()
    {
        detectionCollider = GetComponent<Collider>();
        detectionCollider.enabled = false;
    }

    public override void Spawned()
    {
        detectionCollider.enabled = Object.HasStateAuthority;
    }

    public void SetReferences(Transform oneTarget, Transform twoTarget, TextMeshProUGUI text)
    {
        playerOneTarget = oneTarget;
        playerTwoTarget = twoTarget;
        winText = text;
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority || gameFinished) return;
        if (playerOneTarget == null || playerTwoTarget == null) return;

        int playerCount = 0;

        foreach (PlayerRef player in Runner.ActivePlayers)
        {
            playerCount++;
        }

        if (playerCount < 2) return;

        if (teamOnePlayers.Count > 0 && teamTwoPlayers.Count == 0)
        {
            Vector3 targetPosition = new Vector3(playerTwoTarget.position.x, transform.position.y, playerTwoTarget.position.z);
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Runner.DeltaTime);

            if (Vector3.Distance(transform.position, targetPosition) <= targetDistance)
            {
                FinishGame(1);
            }
        }
        else if (teamTwoPlayers.Count > 0 && teamOnePlayers.Count == 0)
        {
            Vector3 targetPosition = new Vector3(playerOneTarget.position.x, transform.position.y, playerOneTarget.position.z);
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Runner.DeltaTime);

            if (Vector3.Distance(transform.position, targetPosition) <= targetDistance)
            {
                FinishGame(2);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (Object == null || !Object.IsValid || !Object.HasStateAuthority) return;

        NetworkObject player = other.GetComponentInParent<NetworkObject>();

        if (player == null) return;

        PhotonManager photonManager = PhotonManager.Instance;

        if (photonManager == null) return;

        int playerNumber = photonManager.GetPlayerNumber(player.InputAuthority);

        if (playerNumber % 2 != 0)
        {
            teamOnePlayers.Add(player.InputAuthority);
            teamTwoPlayers.Remove(player.InputAuthority);
        }
        else
        {
            teamTwoPlayers.Add(player.InputAuthority);
            teamOnePlayers.Remove(player.InputAuthority);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (Object == null || !Object.IsValid || !Object.HasStateAuthority) return;

        NetworkObject player = other.GetComponentInParent<NetworkObject>();

        if (player == null) return;

        teamOnePlayers.Remove(player.InputAuthority);
        teamTwoPlayers.Remove(player.InputAuthority);
    }

    public override void Render()
    {
        if (gameFinished && displayedWinner != winner)
        {
            displayedWinner = winner;

            if (winText != null)
            {
                winText.text = $"TEAM {winner} WINS!";
            }

            PhotonManager photonManager = PhotonManager.Instance;

            if (photonManager != null)
            {
                photonManager.ShowResultsPanel();
            }
        }
    }

    private void FinishGame(int winningTeam)
    {
        if (resultsSent) return;

        gameFinished = true;
        winner = winningTeam;
        resultsSent = true;

        PhotonManager photonManager = PhotonManager.Instance;

        if (photonManager == null) return;

        foreach (PlayerRef player in Runner.ActivePlayers)
        {
            int playerNumber = photonManager.GetPlayerNumber(player);
            int playerTeam = playerNumber % 2 != 0 ? 1 : 2;

            RPC_RecordMatchResult(player, playerTeam == winningTeam);
        }
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_RecordMatchResult([RpcTarget] PlayerRef target, bool won)
    {
        PlayFabManager playFabManager = FindFirstObjectByType<PlayFabManager>();

        if (playFabManager == null)
        {
            Debug.LogError("No se encontró PlayFabManager en la partida.");
            return;
        }

        playFabManager.RecordMatchResult(won);
    }
}
