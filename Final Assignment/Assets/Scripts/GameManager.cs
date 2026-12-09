using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private AudioSource audioSource;
    [SerializeField] private AudioClip[] sounds;

    public GameObject playerPrefab;
    public GameObject enemyOnePrefab;
    public GameObject cloudPrefab;
    public GameObject coinPrefab;
    public GameObject powerupPrefab;
    private PlayerController player;
    private GameObject playerObject;
    [SerializeField] private CanvasGroup startMessage;

    public TextMeshProUGUI livesText;
    public TextMeshProUGUI scoreText;

    public float horizontalScreenSize;
    public float verticalScreenSize;

    private bool spawning = true;

    public int score;

    // Start is called before the first frame update
    void Start()
    {
        if (SceneManager.GetActiveScene().name == "Game")
        {
            horizontalScreenSize = 10f;
            verticalScreenSize = 7f;
            score = 0;
            scoreText.text = "Score: " + score;
            playerObject = Instantiate(playerPrefab, transform.position, Quaternion.identity);
            player = playerObject.GetComponent<PlayerController>();
            CreateSky();
            StartCoroutine(BeginGame());
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySound(int soundNumber)
    {
        if (soundNumber < 0 || soundNumber >= sounds.Length)
            return;

        audioSource.PlayOneShot(sounds[soundNumber]);
    }

    IEnumerator BeginGame()
    {
        startMessage.alpha = 1f;

        yield return new WaitForSeconds(2f);

        while (startMessage.alpha > 0)
        {
            startMessage.alpha -= Time.deltaTime * 2f;
            yield return null;
        }
        StartCoroutine(CreateEnemy());
        StartCoroutine(CreateCoin());
        StartCoroutine(CreatePowerup());
    }

    IEnumerator CreateEnemy()
    {
        while (spawning)
        {
            GameObject enemy = Instantiate(enemyOnePrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f, 8.5f, 0), Quaternion.Euler(180, 0, 0));
            yield return RandomWait(1.5f, 2.5f);
        }
    }
    IEnumerator CreateCoin()
    {
        while (spawning)
        {
            GameObject coin = Instantiate(coinPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f, Random.Range(-verticalScreenSize, verticalScreenSize) * 0.9f, 0), Quaternion.Euler(0, 0, 0));
            yield return RandomWait(2f, 6f);
        }
    }
    IEnumerator CreatePowerup()
    {
        while (spawning)
        {
            GameObject powerup = Instantiate(powerupPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f, Random.Range(-verticalScreenSize, verticalScreenSize) * 0.9f, 0), Quaternion.Euler(0, 0, 0));
            yield return RandomWait(10f, 18f);
        }
    }

    void CreateSky()
    {
        for (int i = 0; i < 30; i++)
        {
            Instantiate(cloudPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize), Random.Range(-verticalScreenSize, verticalScreenSize), 0), Quaternion.identity);
        }
        
    }
    public void AddScore(int earnedScore)
    {
        score = score + earnedScore;
        scoreText.text = "Score: " + score;
        if (score >= 100)
        {
            StartCoroutine(EndGame(true));
        }
    }

    public void ChangeLivesText (int currentLives)
    {
        livesText.text = "Lives: " + currentLives;
    }
    IEnumerator RandomWait(float minWait, float maxWait)
    {
        float timer = Random.Range(minWait, maxWait);
        yield return new WaitForSeconds(timer);
    }
    public void StartLoseSequence()
    {
        StartCoroutine(EndGame(false));
    }

    public IEnumerator EndGame(bool win)
    {
        if (win)
        {
            spawning = false;
            player.canMove = false;
            Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

            foreach (Enemy enemy in enemies)
            {
                enemy.Die();
            }
            yield return new WaitForSeconds(3f);
            SceneController.LoadWinScreen();
        }
        else
        {
            PlaySound(2);
            Destroy(player.gameObject);
            Debug.Log("Lose coroutine started");
            yield return new WaitForSeconds(3f);
            Debug.Log("Finished waiting");

            yield return null;

            Debug.Log("Passed another frame");

            Debug.Log("Load Lose Screen");
            SceneController.LoadLoseScreen();
        }
    }
}

