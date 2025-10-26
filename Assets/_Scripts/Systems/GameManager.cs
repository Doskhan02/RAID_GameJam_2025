using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private GameData gameData;
    [SerializeField] private CharacterFactory characterFactory;
    [SerializeField] private CharacterSpawner spawner;
    //[SerializeField] private WindowService windowService;
    [SerializeField] private CameraService cameraService;

    private ScoreSystem scoreSystem;

    private float gameSessionTime;
    private float timeBetweenEnemySpawn;

    private bool isGameActive;
    public bool IsGameActive => isGameActive;

    public CharacterFactory CharacterFactory => characterFactory;
    //public WindowService WindowService => windowService;

    protected override void Awake()
    {
        base.Awake();
        Initialize();
    }

    private void Initialize()
    {
        scoreSystem = new ScoreSystem();
        isGameActive = false;
        Application.targetFrameRate = 60;
    }

    public void StartGameCoroutine()
    {
        StartCoroutine(StartGame());
    }

    private IEnumerator StartGame()
    {
        if (isGameActive)
            yield break;

        spawner.SpawnCharacter(CharacterType.Player);
        spawner.SpawnCharacter(CharacterType.AllyCharacter);
        yield return cameraService.ExecuteCutscene();
        gameSessionTime = 0;
        timeBetweenEnemySpawn = gameData.TimeBetweenEnemySpawn;

        scoreSystem.StartGame();
        spawner.OnEnemyDeath += OnEnemyDeath;
        spawner.OnBossDeath += OnBossDeath;
        isGameActive = true;
    }

    private void Update()
    {
        if (!isGameActive)
            return;
        
        gameSessionTime += Time.deltaTime;
        timeBetweenEnemySpawn -= Time.deltaTime;

                
        if (timeBetweenEnemySpawn <= 0)
        {
            spawner.SpawnCharacter(CharacterType.EnemyCharacter);
            timeBetweenEnemySpawn = gameData.TimeBetweenEnemySpawn;
        }


        if (gameSessionTime >= gameData.SessionTimeSeconds)
        {
            StartCoroutine(GameVictory());
        }
    }

    private void OnEnemyDeath(Character enemy)
    {
        scoreSystem.AddScore(enemy.CharacterConfig.score);
    }

    private void OnBossDeath(Character boss)
    {
        StartCoroutine(GameOver());
    }

    private IEnumerator GameVictory()
    {
        Debug.Log("You Won!");
        isGameActive = false;
        spawner.OnEnemyDeath -= OnEnemyDeath;
        yield return spawner.StartCoroutine(spawner.CleanUp());
        scoreSystem.EndGame();
    }

    private IEnumerator GameOver()
    {
        Debug.Log("You Lost:(");
        isGameActive = false;
        spawner.OnEnemyDeath -= OnEnemyDeath;
        yield return spawner.StartCoroutine(spawner.CleanUp());
        scoreSystem.EndGame();
    }
}