using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 1.- Conseguir las sesiones activas
/// 2.-Desplegar todas las sesiones y mostrar su informacion
/// Nombre del server
/// Modo de Juego
/// Nombre del Mapa
/// Jugadores Conectado
/// Capacidad de Jugadores
/// 3.- Borrar los datos
/// 4.- Ordenar los datos
/// 5.- En caso de no haber sesiones debe mostrar un mnensaje de que no encuentra sesiones activas
/// </summary>


public class LobbyManager : MonoBehaviour
{
    [SerializeField] private GameObject noSessionFoundMsg;
    [SerializeField] private GameObject sessionPrefab;
    [SerializeField] private Transform viewportObject;



    private List<ServerDataStruct> serversData;
    //Lo agregado
    private List<GameObject> sessionObjects = new List<GameObject>();

    //En caso de que el script de Lobbies este activo
    private void OnEnable()
    {
        PhotonManager.onSessionListUpdated += OnSessionListUpdated;
    }
    //En caso de que el script de Lobbies no este activo
    private void OnDisable()
    {
        PhotonManager.onSessionListUpdated -= OnSessionListUpdated;
    }

    /// <summary>
    /// Si hay sesiones activas instancias en el canvas las sesiones
    /// </summary>
    public void OnSessionListUpdated()
    {
        Debug.Log("LobbyManager recibio la actualizacion");

        foreach (GameObject session in sessionObjects)
        {
            Destroy(session);
        }

        sessionObjects.Clear();

        if (PhotonManager.sessionList.Count == 0)
        {
            noSessionFoundMsg.SetActive(true);
        }
        else
        {
            noSessionFoundMsg.SetActive(false);

            for (int i = 0; i < PhotonManager.sessionList.Count; i++)
            {
                GameObject session = Instantiate(sessionPrefab, viewportObject);
                sessionObjects.Add(session);

                ServerDataStruct serverData = new ServerDataStruct();
                serverData.serverName = PhotonManager.sessionList[i].Name;
                serverData.currentPlayers = PhotonManager.sessionList[i].PlayerCount;
                serverData.maxPlayers = PhotonManager.sessionList[i].MaxPlayers;
                //serverData.mapName = PhotonManager.sessionList[i].Properties["MapName"].ToString();
                //serverData.gameMode = PhotonManager.sessionList[i].Properties["GameMode"].ToString();
                ///holi

                session.GetComponent<SessionEntry>().SetInfo(serverData);
            }
        }
    }
}

