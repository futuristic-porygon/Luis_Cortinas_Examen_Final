using Fusion;
using TMPro;
using UnityEngine;

public class EscortObject : NetworkBehaviour
{
    [Networked] private NetworkBool playerOneInside { get; set; } //get; set; sirve para que se puedan leer y modificar las variables que son Networked.
    [Networked] private NetworkBool playerTwoInside { get; set; }
    [Networked] private NetworkBool gameFinished { get; set; }
    [Networked] private int winner { get; set; }

    [SerializeField] private Transform playerOneTarget;
    [SerializeField] private Transform playerTwoTarget;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float targetDistance = 0.2f;
    [SerializeField] private TextMeshProUGUI winText;

    private int displayedWinner = -1;
    private Collider detectionCollider;

    private void Awake()
    {
        detectionCollider = GetComponent<Collider>();
        detectionCollider.enabled = false;

        //Se agarra el collider y se desactiva para que no haya conflictos cuando Photon hace spawn
    }

    public override void Spawned()
    {
        detectionCollider.enabled = Object.HasStateAuthority;
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority || gameFinished) return;

        if (playerOneInside && !playerTwoInside) //En el caso que solo el jugador 1 este cerca
        {
            Vector3 targetPosition = new Vector3(playerTwoTarget.position.x, transform.position.y, playerTwoTarget.position.z);
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Runner.DeltaTime);

            if (Vector3.Distance(transform.position, targetPosition) <= targetDistance)
            {
                gameFinished = true;
                winner = 1;
            }
        }
        else if (playerTwoInside && !playerOneInside)//En el caso que solo el jugador 2 este cerca
        {
            Vector3 targetPosition = new Vector3(playerOneTarget.position.x, transform.position.y, playerOneTarget.position.z);
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Runner.DeltaTime);

            if (Vector3.Distance(transform.position, targetPosition) <= targetDistance)
            {
                gameFinished = true;
                winner = 2;
            }
           
        }

        //Y si ambos jugadores estan, no se mueve.
    }

    private void OnTriggerEnter(Collider other) //Para ver que jugador esta en el rango del objeto
    {
        if (Object == null || !Object.IsValid || !Object.HasStateAuthority) return;

        Health health = other.GetComponentInParent<Health>();
        NetworkObject player = other.GetComponentInParent<NetworkObject>();

        if (health == null || player == null) return;

        if (player.InputAuthority == Runner.LocalPlayer)
        {
            playerOneInside = true;
        }
        else
        {
            playerTwoInside = true;
        }
    }

    private void OnTriggerExit(Collider other) //Cuando no hay nadie cerca no se mueve el objeto
    {
        if (Object == null || !Object.IsValid || !Object.HasStateAuthority) return;

        Health health = other.GetComponentInParent<Health>();
        NetworkObject player = other.GetComponentInParent<NetworkObject>();

        if (health == null || player == null) return;

        if (player.InputAuthority == Runner.LocalPlayer)
        {
            playerOneInside = false;
        }
        else
        {
            playerTwoInside = false;
        }
    }

    public override void Render() //Para cuando se gana, sale un TMP en la pantalla para siempre
    {
        if (gameFinished && displayedWinner != winner)
        {
            displayedWinner = winner;
            winText.text = $"PLAYER {winner} WIN";
        }
    }
}
