using Fusion;
using Fusion.Sockets;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;


/// <summary>
/// Callback: Un método que se pasa a otra como argumento. Existe una función receptora que se ejecuta mas tarde.
/// Su función principal es indicar que hacer justo después de que concluya un proceso.
/// </summary>
public class PhotonManager : MonoBehaviour, INetworkRunnerCallbacks

    {
    private NetworkRunner networkRunner;
    [SerializeField] private UnityEvent onPlayerJoined;
    [SerializeField] private NetworkPrefabRef playerPrefab;
    [SerializeField] private Transform playerOneSpawn;
    [SerializeField] private Transform playerTwoSpawn;
    [SerializeField] private float respawnTime = 3f;
    [SerializeField] private Dictionary<PlayerRef, NetworkObject> players = new Dictionary<PlayerRef, NetworkObject>();

    [SerializeField] private GameObject menuPanel;

    private void Awake()
    {
        networkRunner = GetComponent<NetworkRunner>();
        networkRunner.ProvideInput = true;
    }

    private void Start() // Cuando inicia el script
    {
        networkRunner.AddCallbacks(this); // Este runner va a tener vinculadas las callbacks de este script
    }

    // Tarea asincrona que nos inicia la partida

private async Task StartGame(GameMode mode)
    {
        SceneRef gameScene = SceneRef.FromIndex(0); // Referencia de donde esta la escena, ya sea por índice o nombre

        NetworkSceneInfo sceneInfo = new NetworkSceneInfo(); // En esta variable voy a guardar las escenas a usar en mi juego, solo mientras estoy jugando
                                                             // 0 menu / 1 primer mapa / 2 segundo mapa / 3 menu de zombies

        if (gameScene.IsValid) // revisa que el índice sea válido
        {
            sceneInfo.AddSceneRef(gameScene,LoadSceneMode.Additive); // añadimos la escena a la lista de escenas que podemos usar
        }
        else
        {
            Debug.LogError("Escena no valida");
        }

        // argumentos son como los parametros de un método, sin embargo, argumentos se refiere a los datos que pide una llamada a la api
        await networkRunner.StartGame(new StartGameArgs()
        {
            GameMode = mode,
            SessionName = "00001", // esto me sirve para que solo haya una partida en todo el juego, no puede haber más de una sesion con el mismo nombre
            Scene = sceneInfo,
            CustomLobbyName = "Looby de pruebas para clase"
        });
    }


public void StartGameAsHost()
    {
        if (menuPanel != null) menuPanel.SetActive(false);

        Task startGame = StartGame(GameMode.Host);
    }


public void StartGameAsClient()
    {
        if (menuPanel != null) menuPanel.SetActive(false);

        Task startGame = StartGame(GameMode.Client);
    }

    //Se manda lamar cuando te conectas, ya sea como clliente o host
    public void OnConnectedToServer(NetworkRunner runner)
    {
    }
    //Cuando empieza a intentar conectarte al server pero falla
    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
    {
    }
    //Cuando empieza a intentar conectarte al server
    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token)
    {
    }

    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data)
    {
    }
    //Cuando te desconectas, se va el internet o cierras el juego
    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
    {
    }
    //Alguien sale
    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken)
    {
    }

    public void OnInput(NetworkRunner runner, NetworkInput input)
    {
        
        if (InputManager.Instance == null) return;

        NetworkInfoData data = new NetworkInfoData()
        {
            movementAxis = InputManager.Instance.GetMoveInput(),
            runInputPressed = InputManager.Instance.WasRunInputPressed(),
            movingBackwards = InputManager.Instance.IsMovingBackwards(),
            movingOnXAxis = InputManager.Instance.IsMovingOnXAxis(),

            mouseDeltaX = InputManager.Instance.GetYaw(),
            mouseDeltaY = InputManager.Instance.GetPitch(),

            shootPressed = InputManager.Instance.IsShootPressed()
        };

        input.Set(data);
    }

    //Cuando se intenta mandar un imput pero se piede el paquere
    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input)
    {
    }
    
    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
    {      
    }

    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
    {
    }
    //Cuando un jugador entra a partida
    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        if (runner.IsServer)
        {
            Transform spawnPoint = players.Count == 0 ? playerOneSpawn : playerTwoSpawn;
            players.Add(player, runner.Spawn(playerPrefab, spawnPoint.position, spawnPoint.rotation, player));
        }

        onPlayerJoined?.Invoke();
    }

    public void RespawnPlayer(PlayerRef player)
    {
        if (!networkRunner.IsServer) return;

        StartCoroutine(RespawnPlayerCoroutine(player));
    }

    private IEnumerator RespawnPlayerCoroutine(PlayerRef player)
    {
        yield return new WaitForSeconds(respawnTime);

        if (!players.ContainsKey(player)) yield break;

        Transform spawnPoint = player == networkRunner.LocalPlayer ? playerOneSpawn : playerTwoSpawn;
        players[player] = networkRunner.Spawn(playerPrefab, spawnPoint.position, spawnPoint.rotation, player);
    }

    //Cuando un jugador sle de a partida
    // Cuando un jugador se sale
    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        if (players.TryGetValue(player, out NetworkObject playerObject))
        {
            if (playerObject != null && playerObject.IsValid)
            {
                runner.Despawn(playerObject);
            }

            players.Remove(player);
        }
    }
    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress)
    {
    }
    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data)
    {
    }
    //Cuando cargauna escena
    public void OnSceneLoadDone(NetworkRunner runner)
    {
    }
    //Cuandop empieza a cargar una escena
    public void OnSceneLoadStart(NetworkRunner runner)
    {
    }
    //Cuando se crea una partida y temina/elimina una partida, tanto pub como privs
    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
    {
    }
    //Cuando el host o server
    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
    {
    }

    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message)
    {
    }
}
