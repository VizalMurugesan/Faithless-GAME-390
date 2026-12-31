using System.Collections;
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class TempWaveHandler : MonoBehaviour
{
    List<GameObject> players = new List<GameObject>();
    public GameObject gameOverCanvas;
    public GameObject menuButton;
    public int deadPlayers = 0;

    [SerializeField] EnemyCollection[] waves;
    int currentWaveIndex = 0;
    int waveDifficulty = 0;
    bool spawning = true;

    [SerializeField] float spawnRange = 10f;
    [SerializeField] float spawnInterval = 1f;
    int maxEnemiesPerWave;
    int currentEnemiesInWave = 0;

    [SerializeField] GameObject chest;

    int requiredKills = 0;
    int maxRequiredKills = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        players.AddRange(GameObject.FindGameObjectsWithTag("Player"));
        maxEnemiesPerWave = maxRequiredKills + 10;
        Debug.Log("Found " + players.Count + " players.");
        StartCoroutine(SpawnWave());
        requiredKills = maxRequiredKills;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void CheckGameOver()
    {
        deadPlayers++;
        if (deadPlayers >= players.Count)
        {
            gameOverCanvas.SetActive(true);
            foreach (GameObject player in players)
            {
                player.GetComponent<PlayerInput>().SwitchCurrentActionMap("UI");
                player.transform.GetChild(1).GetChild(1).GetComponent<MultiplayerEventSystem>().SetSelectedGameObject(menuButton);
            }
            EndGame();
        }
    }

    public void ReduceRequiredKills(GameObject enemy)
    {
        requiredKills--;
        if (requiredKills <= 0)
        {
            spawning = false;
            StopCoroutine(SpawnWave());
            EndWave();
            Instantiate(chest, enemy.transform.position, Quaternion.identity);
            StartCoroutine(PauseWaves());
        }
    }

    IEnumerator PauseWaves()
    {      
        yield return new WaitForSeconds(20f);
        spawning = true;
        StartCoroutine(SpawnWave());
    }

    void EndWave()
    {
        foreach(GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Destroy(enemy);
        }
        currentWaveIndex++;
        waveDifficulty = Mathf.FloorToInt(currentWaveIndex % 5);
        maxRequiredKills += 5;
        requiredKills = maxRequiredKills;
        maxEnemiesPerWave = maxRequiredKills + 10;
        currentEnemiesInWave = 0;

        foreach(GameObject player in players)
        {
            HealthSystem stats = player.GetComponent<HealthSystem>();
            stats.Heal(stats.maxHealth);
            player.GetComponent<PlayerMovement>().Revive();
        }

        foreach(GameObject player in players)
        {
            player.GetComponent<InteractionManager>().chestsAvailable++;
        }
        spawnInterval = Mathf.Max(0.5f, spawnInterval - 0.1f);
    }

    void EndGame()
    {
        spawning = false;
        StopAllCoroutines();
    }

    IEnumerator SpawnWave()
    {
        Debug.Log("Spawning Wave " + (currentWaveIndex + 1));
        for (int i = 0; i < maxEnemiesPerWave; i++)
        {
            foreach (GameObject player in players)
            {
                yield return new WaitForSeconds(spawnInterval);
                Vector2 spawnPos = (Vector2)player.transform.position + UnityEngine.Random.insideUnitCircle * spawnRange;
                if (Physics2D.OverlapCircleAll(spawnPos, 1f).Length > 0)
                {
                    i--;
                    continue;
                }
                Instantiate(waves[waveDifficulty].enemies[UnityEngine.Random.Range(0, waves[waveDifficulty].enemies.Length)], spawnPos, Quaternion.identity);
            }
        }
        
    }


    [System.Serializable]
    public struct EnemyCollection
    {
        public GameObject[] enemies;
    }
}
