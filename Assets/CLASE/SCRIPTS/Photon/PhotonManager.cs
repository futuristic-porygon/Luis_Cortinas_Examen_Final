using Fusion;
using Fusion.Sockets;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using WebSocketSharp;



/// <summary>
/// Callback: Un método que se pasa a otra como argumento. Existe una función receptora que se ejecuta mas tarde.
/// Su función principal es indicar que hacer justo después de que concluya un proceso.
/// </summary>
/// El network runner es quien controla todas las funciones en Unity
public class PhotonManager : MonoBehaviour, INetworkRunnerCallbacks

{
    public static PhotonManager Instance;

    [SerializeField] private UnityEvent eventos;

    private NetworkRunner networkRunner;
    [SerializeField] private UnityEvent onPlayerJoined;
    [SerializeField] private NetworkPrefabRef playerPrefab;
    [SerializeField] private Transform[] playerSpawnPoints;
    [SerializeField] private float respawnTime = 3f;
    [SerializeField] private Dictionary<PlayerRef, NetworkObject> players = new Dictionary<PlayerRef, NetworkObject>();
    [SerializeField] private Dictionary<PlayerRef, int> playerSpawnIndices = new Dictionary<PlayerRef, int>();
    private Dictionary<PlayerRef, int> playerKills = new Dictionary<PlayerRef, int>();

    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject serversPanel;
    [SerializeField] private GameObject createPanel;
    [SerializeField] private GameObject joinPanel;
    [SerializeField] private GameObject connectingPanel;


    [SerializeField] private GameObject statsPanel;

    [SerializeField] private GameObject resultsPanel;
    [SerializeField] private TMPro.TextMeshProUGUI resultsText;
   

    [SerializeField] private GameObject disconnectPanel;

    [SerializeField] private GameObject noServersText;
    [SerializeField] private GameObject noServersTextMenu;
    [SerializeField] private GameObject noGameText;

    [SerializeField] private TMPro.TMP_InputField sessionName;
    [SerializeField] private TMPro.TMP_Dropdown playerCount;
    [SerializeField] private UnityEngine.UI.Toggle privateServer;


    public static event Action onSessionListUpdated; //Es un evento que guarda // Lobby Manager // Message
    public static List<SessionInfo> sessionList = new List<SessionInfo>();

    public NetworkRunner runner;
    private void Awake()
    {
        Instance = this;

        networkRunner = GetComponent<NetworkRunner>();
        runner = networkRunner;
        networkRunner.ProvideInput = true;
    }

    private void Start() // Cuando inicia el script
    {
        networkRunner.AddCallbacks(this); // Este runner va a tener vinculadas las callbacks de este script
    }
    //Cositas agregadas
    private void Update()
    {
        if (startPanel != null && startPanel.activeSelf && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            StartConnection();
        }
    }

    public void ToggleStatsPanel()
    {
        statsPanel.SetActive(!statsPanel.activeSelf);
    }
    public void OpenServers()
    {
        menuPanel.SetActive(false);
        serversPanel.SetActive(true);
    }

    public void OpenCreate()
    {
        serversPanel.SetActive(false);
        createPanel.SetActive(true);
    }

    public void OpenJoin()
    {
        serversPanel.SetActive(false);
        joinPanel.SetActive(true);
        noGameText.SetActive(false);
    }

    public void JoinGame()
    {
        noGameText.SetActive(true);
    }

    public void BackToServers()
    {
        createPanel.SetActive(false);
        joinPanel.SetActive(false);
        serversPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        serversPanel.SetActive(false);
        statsPanel.SetActive(false);
        menuPanel.SetActive(true);
    }
    //Terminaron cositas agregadas
    /// <summary>
    /// En este lobby el server (photon) sabe que existes, de ahi tu puedes ir a cualquier lado
    /// ya sea una partida, una party o cualquier lugar del menu que el juego te permita
    /// 
    /// Desde el Lobby tenemos accesso a saber todas las partidas que existen, que otros jugadores hay conectados
    /// </summary>
    /// <returns></returns>
    /// 
    private async void StartConnection()
    {
        startPanel.SetActive(false);
        connectingPanel.SetActive(true);

        await ConnectToServerLobby();

        connectingPanel.SetActive(false);
        menuPanel.SetActive(true);
    }
    public async Task ConnectToServerLobby()
    {
        connectingPanel.SetActive(true);

        await Task.Yield();

        await networkRunner.JoinSessionLobby(SessionLobby.ClientServer);

        connectingPanel.SetActive(false);
        menuPanel.SetActive(true);
    }
    private async Task StartGame(GameMode mode)
    {
        SceneRef gameScene = SceneRef.FromIndex(0); // Referencia de donde esta la escena, ya sea por índice o nombre

        NetworkSceneInfo sceneInfo = new NetworkSceneInfo(); // En esta variable voy a guardar las escenas a usar en mi juego, solo mientras estoy jugando
                                                             // 0 menu / 1 primer mapa / 2 segundo mapa / 3 menu de zombies

        if (gameScene.IsValid) // revisa que el índice sea válido
        {
            sceneInfo.AddSceneRef(gameScene, LoadSceneMode.Additive); // añadimos la escena a la lista de escenas que podemos usar
        }
        else
        {
            Debug.LogError("Escena no valida");
        }

        // argumentos son como los parametros de un método, sin embargo, argumentos se refiere a los datos que pide una llamada a la api

        var result = await networkRunner.StartGame(new StartGameArgs()
        {
            GameMode = mode,
            SessionName = sessionName.text,
            Scene = sceneInfo,
            PlayerCount = int.Parse(playerCount.options[playerCount.value].text),
            IsVisible = !privateServer.isOn,
        });

        if (result.Ok)
        {
            serversPanel.SetActive(false);
            createPanel.SetActive(false);
            joinPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("No se pudo crear el servidor: " + result.ShutdownReason);
        }
    }

    public async void StartQuickMatch()
    {
        connectingPanel.SetActive(true);

        SessionInfo availableSession = PhotonManager.sessionList.Find(session =>
            session.IsOpen && session.PlayerCount < session.MaxPlayers
        );

        if (availableSession != null)
        {
            Debug.Log("Partida disponible encontrada: " + availableSession.Name);

            await StartCustomMatch(GameMode.Client, availableSession.Name);
        }
        else
        {
            Debug.Log("No hay partidas disponibles. Creando un nuevo servidor.");

            sessionName.text = GenericFunctions.RandomName(6);

            privateServer.isOn = false;
            await StartCustomMatch(GameMode.Host);
        }
    }


    public async void JoinRandomServer()
    {
        SessionInfo availableSession = PhotonManager.sessionList.Find(session =>
            session.IsOpen && session.PlayerCount < session.MaxPlayers
        );

        if (availableSession != null)
        {
            Debug.Log("Partida disponible encontrada: " + availableSession.Name);

            await StartCustomMatch(GameMode.Client, availableSession.Name);
        }
        else
        {
            Debug.Log("No hay servidores disponibles.");

            noServersTextMenu.SetActive(true);

            StartCoroutine(HideNoServersMessage());
        }
    }

    private IEnumerator HideNoServersMessage()
    {
        yield return new WaitForSeconds(3f);

        noServersTextMenu.SetActive(false);
    }


    public async Task StartCustomMatch(GameMode mode)
    {
        connectingPanel.SetActive(true);

        SceneRef gameScene = SceneRef.FromIndex(0); // Referencia de donde esta la escena, ya sea por índice o nombre

        NetworkSceneInfo sceneInfo = new NetworkSceneInfo(); // En esta variable voy a guardar las escenas a usar en mi juego, solo mientras estoy jugando
                                                             // 0 menu / 1 primer mapa / 2 segundo mapa / 3 menu de zombies

        if (gameScene.IsValid) // revisa que el índice sea válido
        {
            sceneInfo.AddSceneRef(gameScene, LoadSceneMode.Additive); // añadimos la escena a la lista de escenas que podemos usar
            sessionName.text = sessionName.text.IsNullOrEmpty() ? GenericFunctions.RandomName(5) : sessionName.text;
        }
        else
        {
            Debug.LogError("Escena no valida");
            connectingPanel.SetActive(false);
            return;
        }

        // argumentos son como los parametros de un método, sin embargo, argumentos se refiere a los datos que pide la llamada a la api
        var result = await networkRunner.StartGame(new StartGameArgs()
        {
            GameMode = mode,
            SessionName = sessionName.text,
            Scene = sceneInfo,
            PlayerCount = mode == GameMode.Host ? 10 : int.Parse(playerCount.options[playerCount.value].text),
            IsVisible = !privateServer.isOn,
        });

        connectingPanel.SetActive(false);

        if (result.Ok)
        {
            serversPanel.SetActive(false);
            createPanel.SetActive(false);
            joinPanel.SetActive(false);
            menuPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("No se pudo crear el servidor: " + result.ShutdownReason);
            createPanel.SetActive(true);
        }
    }


    public async Task StartCustomMatch(GameMode mode, string serverName)
    {
        networkRunner.ProvideInput = true;

        connectingPanel.SetActive(true);

        var scene = SceneRef.FromIndex(0);
        var sceneInfo = new NetworkSceneInfo();
        sceneInfo.AddSceneRef(scene, LoadSceneMode.Additive);

        var result = await networkRunner.StartGame(new StartGameArgs
        {
            GameMode = mode,
            SessionName = serverName,
            Scene = sceneInfo,
            PlayerCount = 2
        });

        connectingPanel.SetActive(false);

        if (result.Ok)
        {
            serversPanel.SetActive(false);
            joinPanel.SetActive(false);
            menuPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("No se pudo unir a la partida: " + result.ShutdownReason);
        }
    }
    public void CreateServer()
    {
        Debug.Log("Boton Crear servidor presionado");

        if (networkRunner.IsInSession)
        {
            Debug.Log("El runner ya esta en una sesion");
            return;
        }

        createPanel.SetActive(false);
        serversPanel.SetActive(false);

        Task startGame = StartCustomMatch(GameMode.Host);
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
            if (playerSpawnPoints == null || playerSpawnPoints.Length == 0)
            {
                Debug.LogError("No hay Spawn Points asignados");
                return;
            }

            int spawnIndex = -1;

            for (int i = 0; i < playerSpawnPoints.Length; i++)
            {
                if (!playerSpawnIndices.ContainsValue(i))
                {
                    spawnIndex = i;
                    break;
                }
            }

            if (spawnIndex == -1)
            {
                Debug.LogError("No hay Spawn Points disponibles");
                return;
            }

            Transform spawnPoint = playerSpawnPoints[spawnIndex];

            players.Add(player, runner.Spawn(playerPrefab, spawnPoint.position, spawnPoint.rotation, player));
            playerKills[player] = 0;
            playerSpawnIndices.Add(player, spawnIndex);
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

        int spawnIndex = playerSpawnIndices[player];
        Transform spawnPoint = playerSpawnPoints[spawnIndex];

        players[player] = networkRunner.Spawn(playerPrefab, spawnPoint.position, spawnPoint.rotation, player);

        PlayerMovement playerMovement = players[player].GetComponent<PlayerMovement>();

        if (playerMovement != null)
        {
            playerMovement.SetKills(playerKills[player]);
        }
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
            playerSpawnIndices.Remove(player);
            playerKills.Remove(player);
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

    /// <summary>
    /// Este callback se manda llamar automaticamente cuando el runner detecta que se creo o se elimino una sesion
    /// 
    /// El runner de photon siempre sabe cuantas sesiones hay disponibles
    /// 
    /// Depende del input del usuario o configuracion nuestra sobre el juego, cada cuando se actualiza visualmente la lista de servidores
    /// 
    /// Con estar conectados al ClientServer este ya recibe su callback
    /// 
    /// La lista de sesiones sessionList contiene todas las sesiones activas
    /// </summary>
    ///                             
    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
    {
        PhotonManager.sessionList = sessionList;

        Debug.Log("Lista de sesiones recibida: " + sessionList.Count);

        foreach (SessionInfo session in sessionList)
        {
            Debug.Log("Sesion: " + session.Name +
                " | Jugadores: " + session.PlayerCount +
                "/" + session.MaxPlayers);
        }

        onSessionListUpdated?.Invoke();
    }
    //Cuando el host o server
    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
    {
    }

    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message)
    {
    }

    public void Metodo2()
    {
        Debug.Log("Metodo2");
    }

    public int GetPlayerNumber(PlayerRef player)
    {
        if (playerSpawnIndices.TryGetValue(player, out int spawnIndex))
        {
            return spawnIndex + 1;
        }

        return player.PlayerId;
    }

    public void AddPlayerKill(PlayerRef player)
    {
        if (!networkRunner.IsServer) return;

        if (!playerKills.ContainsKey(player)) return;

        playerKills[player]++;

        if (players.TryGetValue(player, out NetworkObject playerObject))
        {
            if (playerObject != null && playerObject.IsValid)
            {
                PlayerMovement playerMovement = playerObject.GetComponent<PlayerMovement>();

                if (playerMovement != null)
                {
                    playerMovement.SetKills(playerKills[player]);
                }
            }
        }
    }
    public void ShowResultsPanel()
    {
        resultsPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public async void ReturnToMenu()
    {
        if (networkRunner == null) return;

        await networkRunner.Shutdown(false);
    }
    public void ReturnFromDisconnect()
    {
        disconnectPanel.SetActive(false);
        menuPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
