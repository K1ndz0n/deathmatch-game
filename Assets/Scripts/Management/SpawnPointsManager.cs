using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnPointsManager : NetworkBehaviour
{
    [SerializeField] private Transform[] spawnPoints;

    private readonly HashSet<ulong> spawnedClients = new();
    private int nextIndex;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        NetworkManager.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.OnClientDisconnectCallback += OnClientDisconnected;
        NetworkManager.SceneManager.OnLoadEventCompleted += OnSceneLoadCompleted;

        PlaceExistingPlayers();
    }

    public override void OnNetworkDespawn()
    {
        if (!IsServer || NetworkManager == null) return;

        NetworkManager.OnClientConnectedCallback -= OnClientConnected;
        NetworkManager.OnClientDisconnectCallback -= OnClientDisconnected;

        if (NetworkManager.SceneManager != null)
        {
            NetworkManager.SceneManager.OnLoadEventCompleted -= OnSceneLoadCompleted;
        }
    }

    private void OnSceneLoadCompleted(
        string sceneName,
        LoadSceneMode loadSceneMode,
        List<ulong> clientsCompleted,
        List<ulong> clientsTimedOut)
    {
        PlaceExistingPlayers();
    }

    private void OnClientConnected(ulong clientId)
    {
        MovePlayerToNextSpawn(clientId);
    }

    private void OnClientDisconnected(ulong clientId)
    {
        spawnedClients.Remove(clientId);
    }

    private void PlaceExistingPlayers()
    {
        foreach (var client in NetworkManager.ConnectedClientsList)
        {
            MovePlayerToNextSpawn(client.ClientId);
        }
    }
    
    public void MovePlayerToNextSpawn(ulong clientId, bool forceRespawn = false)
    {
        if (!IsServer) return;
        if (spawnPoints == null || spawnPoints.Length == 0) return;
        if (!forceRespawn && spawnedClients.Contains(clientId)) return;
        if (!NetworkManager.ConnectedClients.TryGetValue(clientId, out var client)) return;

        var playerObj = client.PlayerObject;
        if (playerObj == null) return;

        Transform point = spawnPoints[nextIndex % spawnPoints.Length];
        nextIndex++;

        var cc = playerObj.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        playerObj.transform.SetPositionAndRotation(point.position, point.rotation);

        if (cc != null) cc.enabled = true;

        spawnedClients.Add(clientId);
    }
}