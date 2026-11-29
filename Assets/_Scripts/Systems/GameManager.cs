using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private GameData gameData;
    [SerializeField] private CharacterFactory characterFactory;
    [SerializeField] private CharacterSpawner spawner;
    [SerializeField] private WindowService windowService;
    [SerializeField] private CameraService cameraService;
    
    public event Action OnGameStart;
    public event Action OnGameEnd;

    private ScoreSystem scoreSystem;

    public ScoreSystem ScoreSystem => scoreSystem;

    private bool isGameActive;
    private bool _lastWave;
    public bool IsGameActive => isGameActive;

    public CharacterFactory CharacterFactory => characterFactory;
    public WindowService WindowService => windowService;

    private Coroutine waveCoroutine;
    
    private Coroutine _restartCoroutine;

    protected override void Awake()
    {
        base.Awake();
        Initialize();
    }

    private void Initialize()
    {
        scoreSystem = new ScoreSystem();
        windowService.Initialize();
        isGameActive = false;
        Application.targetFrameRate = 60;
    }

    public void StartGameCoroutine()
    {
        if (isGameActive) return;
        StartCoroutine(StartGame());
    }

    private IEnumerator StartGame()
    {
        if (isGameActive) yield break;
        
        _lastWave = false;
        spawner.SpawnCharacter(CharacterType.Player);
        cameraService.StartCutscene();
        yield return new WaitForSeconds(5.7f);
        spawner.SpawnCharacter(CharacterType.AllyCharacter); // босс
        
        windowService.ShowWindow<GameplayWindow>(true);
        scoreSystem.StartGame();
        spawner.OnEnemyDeath += OnEnemyDeath;
        spawner.OnBossDeath += OnBossDeath;
        isGameActive = true;
        OnGameStart?.Invoke();

        // Запускаем волны
        waveCoroutine = StartCoroutine(StartWaves());
    }

    private IEnumerator StartWaves()
    {
        _lastWave = false;
        GameData.WaveData[] waves = gameData.waves;

        for (int waveIndex = 0; waveIndex < waves.Length; waveIndex++)
        {
            if (!isGameActive) yield break;

            GameData.WaveData wave = waves[waveIndex];
            Debug.Log($"Starting Wave {waveIndex + 1}: {wave.CurrentWaveEnemyAmount} enemies (prefab index {wave.WaveEnemyIndex})");

            // Спауним всех врагов в волне
            for (int i = 0; i < wave.CurrentWaveEnemyAmount; i++)
            {
                if (!isGameActive) yield break;
                
                yield return null;
                spawner.SpawnEnemyCharacter(wave.WaveEnemyIndex);
            }

            // Ждём между волнами (если это не последняя волна)
            if (waveIndex < waves.Length - 1)
            {
                yield return new WaitForSeconds(wave.TimeBetweenWave);
            }

            yield return null;
        }

        // Все волны завершены — начинаем таймер до победы
        if (isGameActive)
        {
            Debug.Log("All waves completed. Starting victory timer...");
            _lastWave = true;
        }
    }

    private void OnEnemyDeath(Character enemy)
    {
        scoreSystem.AddScore(enemy.CharacterConfig.score);
        
        // Проверяем, остались ли ещё враги
        bool anyEnemyAlive = false;
        foreach (var character in characterFactory.ActiveCharacters)
        {
            if (character.CharacterType == CharacterType.EnemyCharacter)
            {
                anyEnemyAlive = true;
                break;
            }
        }

        Debug.Log($"[OnEnemyDeath]AnyEnemy:{anyEnemyAlive}, isGameActive:{isGameActive}, lastWave:{_lastWave}");
        if (!anyEnemyAlive && isGameActive && _lastWave)
        {
            // Все враги убиты → победа
            StartCoroutine(GameVictory());
        }
    }

    private void OnBossDeath(Character boss)
    {
        Debug.Log("!!! OnBossDeath вызван для босса: " + boss.name + " в момент IsGameActive = " + isGameActive);
        StopCoroutine(waveCoroutine); // останавливаем волны при смерти босса
        _lastWave =  false;
        StartCoroutine(GameOver());
    }

    private IEnumerator GameVictory()
    {
        Debug.Log("You Won!");
        isGameActive = false;
        spawner.OnEnemyDeath -= OnEnemyDeath;
        spawner.OnBossDeath -= OnBossDeath;
        yield return spawner.StartCoroutine(spawner.CleanUp());
        OnGameEnd?.Invoke();
        WindowService.HideAllWindows(true);
        WindowService.ShowWindow<VictoryWindow>(false);
        scoreSystem.EndGame();
    }

    private IEnumerator GameOver()
    {
        Debug.Log("You Lost :(");
        isGameActive = false;
        spawner.OnEnemyDeath -= OnEnemyDeath;
        spawner.OnBossDeath -= OnBossDeath;
        yield return spawner.StartCoroutine(spawner.CleanUp());
        OnGameEnd?.Invoke();
        scoreSystem.EndGame();
        WindowService.HideAllWindows(true);
        WindowService.ShowWindow<DefeatWindow>(false);
    }

    public void Restart()
    {
        if(_restartCoroutine == null)
            StartCoroutine(RestartCoroutine());
    }

    private IEnumerator RestartCoroutine()
    {
        if (isGameActive)
        {
            yield return StartCoroutine(GameOver());
        }
        yield return new WaitForEndOfFrame();
        yield return StartCoroutine(StartGame());
        _restartCoroutine = null;
    }
}