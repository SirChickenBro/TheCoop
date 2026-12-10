using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : NetworkBehaviour
{
    [SerializeField]
    private GameObject m_playerPrefab;

    [SerializeField]
    private List<ResourcePallet> m_pallets;

    public NetworkVariable<int> m_woodResource = new(0);
    public NetworkVariable<int> m_stoneResource = new(0);
    public NetworkVariable<int> m_cubeHealth = new(25);

    [SerializeField]
    private Vector3[] m_spawnPositions =
    {
        new Vector3(0,0,0)
    };

    private readonly Dictionary<ulong, int> m_spawnSlots = new();

    public static GameManager instance;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {

    }
    
    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        if (IsServer == false)
            return;
        NetworkManager.OnClientConnectedCallback += SpawnPlayer;
        NetworkManager.SceneManager.OnLoadEventCompleted += HandleSceneLoadCompleted;
        /*
        foreach(ResourcePallet pallet in m_pallets)
        {
            pallet.OnPalletFilled += CheckWinCondition;
        }
        */
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer)
        {
            NetworkManager.OnClientConnectedCallback -= SpawnPlayer;
            NetworkManager.SceneManager.OnLoadEventCompleted -= HandleSceneLoadCompleted;
            
            
            /*
            foreach (ResourcePallet pallet in m_pallets)
            {
                pallet.OnPalletFilled -= CheckWinCondition;
            }
            */
        }
        m_spawnSlots.Clear();

        base.OnNetworkDespawn();
    }

    private void SpawnPlayer(ulong clientID)
    {
        if (!IsServer || !NetworkManager.ConnectedClients.TryGetValue(clientID, out var client)
            || client.PlayerObject != null)
            return;

        for (int slot = 0; slot < m_spawnPositions.Length; slot++)
        {
            if (m_spawnSlots.ContainsValue(slot))
                continue;

            GameObject player = Instantiate(m_playerPrefab, m_spawnPositions[slot],
                m_playerPrefab.transform.rotation);
            player.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientID, true);
            m_spawnSlots[clientID] = slot;
            player.GetComponent<PlayerController>().playerNum=slot+1;
            return;
        }

        Debug.LogWarning($"No free spawn position for client {clientID}.");
    }

    private void ReleaseSpawnSlot(ulong clientID)
    {
        m_spawnSlots.Remove(clientID);
    }

    private void HandleSceneLoadCompleted(string sceneName, LoadSceneMode loadSceneMode,
        List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        foreach ( ulong clientId in clientsCompleted)
        {
            SpawnPlayer(clientId);
        }
    }

       /*
    private void CheckWinCondition()
    {
        int points = 0;
        foreach(ResourcePallet pallet in m_pallets)
        {
            points += pallet.StackedResources;
        }

        if(points >= m_pallets.Count * 3)
        {
            NetworkManager.SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
        }
    }
       */
    
    public void CheckLossCondition()
    {
        if(!IsServer)
            return;
        
        if(m_cubeHealth.Value <= 0)
        {
            
            //NetworkManager.SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
        }
    }
}
