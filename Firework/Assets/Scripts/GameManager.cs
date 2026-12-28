using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject fireworkPickupPrefab;
    [SerializeField] private GameObject shieldPickupPrefab;
    [SerializeField] private GameObject healthBarPrefab;
    [SerializeField] private GameObject hpBarContainer;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private GameObject[] pickupSpawnpoints;
    [SerializeField] private GameObject winScreen;

    [SerializeField] private Sprite[] playerImages;

    public static GameManager Instance { get; private set; }

    public bool GameRunning = false;

    public List<PlayerController> players = new List<PlayerController>();

    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        InvokeRepeating("TrySpawnPickup", 1f, 3f);
    }



    public void OnPlayerJoined(PlayerInput playerInput)
    {
        PlayerController player = playerInput.GetComponent<PlayerController>();

        HealthBar healthBarScript = Instantiate(
            healthBarPrefab,
            hpBarContainer.transform
        ).GetComponent<HealthBar>();

        
        player.transform.position = spawnPoints[players.Count].position;
        
        Sprite pSprite = playerImages[players.Count];
        if(pSprite != null)
        {
            player.playerImage.sprite = pSprite;
        }

        healthBarScript.SetName("P" + (players.Count + 1));

        player.healthBar = healthBarScript;

        players.Add(player);
    }

    public void CheckIfGameHasShouldEnd()
    {
        int alivePlayers = 0;
        foreach (PlayerController player in players)
        {
            if (player.IsAlive)
            {
                alivePlayers++;
            }
        }

        if(alivePlayers <= 1)
        {
            winScreen.SetActive(true);
            for(int i = 0; i < players.Count; i++)
            {
                if(players[i].IsAlive)
                {
                    WinScreen.Instance.ShowWinner("P"+(i +1).ToString());
                    break;
                }
            }
        }
    }


    private bool TrySpawnPickup()
    {
        if(!GameRunning)
        {
            return false;
        }

        int chance = UnityEngine.Random.Range(0, 100);
        GameObject pickupPrefab = null;

        if(chance >= 90)
        {
            pickupPrefab = shieldPickupPrefab;
        }
        else
        {
            pickupPrefab = fireworkPickupPrefab;
        }

        int randomIndex = UnityEngine.Random.Range(0, pickupSpawnpoints.Length);
        GameObject spawnPoint = pickupSpawnpoints[randomIndex];

        if (spawnPoint.transform.childCount == 0)
        {
            GameObject pickup = Instantiate(pickupPrefab, spawnPoint.transform.position, Quaternion.identity);
            pickup.transform.SetParent(spawnPoint.transform);
            return true;
        }
        return false;
    }

    public void StartGame()
    {
        if (players.Count < 2)
        {
            return;
        }
        GameRunning = true;
    }

}
