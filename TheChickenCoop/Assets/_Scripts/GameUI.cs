using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using TMPro;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameObject _leaderboardPanel;
    PlayerController[] players;
    public static GameUI instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {

       _leaderboardPanel.SetActive(false);
        players = FindObjectsByType<PlayerController>();
       Debug.Log(players[0].kills);
       
    }

    public void OnToggleLeaderboard()
    {
        if (!_leaderboardPanel.activeSelf)
        {
            _leaderboardPanel.SetActive(true);
        }
        else
        {
            _leaderboardPanel.SetActive(false);
        }
    }

    public void updateStatsText()
    {
        foreach(PlayerController player in players)
        {
            Debug.Log(player.kills);
        }
    }

}
