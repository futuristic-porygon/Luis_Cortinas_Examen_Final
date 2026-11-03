using Fusion;
using TMPro;
using UnityEngine;
//Para los puntos extra, cuando la vida llega a 0 muestra un texto por 3 segundos que indica quien mato a quien
//Trabaja en conjunto con el script de Health
public class KillFeed : NetworkBehaviour
{
    [SerializeField] private TextMeshProUGUI killText;
    [SerializeField] private float messageTime = 3f;

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    public void RPC_ShowKill(int attacker, int victim)
    {
        if (killText == null) return;

        killText.text = $"PLAYER {attacker} KILLED {victim}";

        CancelInvoke(nameof(ClearMessage));
        Invoke(nameof(ClearMessage), messageTime);
    }

    private void ClearMessage()// Limpia el TMP en lugar de desactivar todo el canvas porque este mismo canvas se usa para indicar quien gana la partida
    {
        if (killText != null)
        {
            killText.text = "";
        }
    }
}
