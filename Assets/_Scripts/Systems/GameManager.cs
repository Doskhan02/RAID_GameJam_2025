using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private GameData gameData;
    [SerializeField] private CharacterFactory characterFactory;
    //[SerializeField] private WindowService windowService;

    private ScoreSystem scoreSystem;

    private float gameSessionTime;
    private float timeBetweenEnemySpawn;

    private bool isGameActive;

    public static GameManager Instance { get; private set; }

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
    }

    public void StartGame()
    {
        if (isGameActive)
            return;

        Character player = characterFactory.GetCharacter(CharacterType.Player);
        player.transform.position = Vector3.zero;
        player.gameObject.SetActive(true);
        player.Initialize();

        gameSessionTime = 0;
        timeBetweenEnemySpawn = gameData.TimeBetweenEnemySpawn;

        scoreSystem.StartGame();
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
            SpawnEnemy();
            timeBetweenEnemySpawn = gameData.TimeBetweenEnemySpawn;
        }


        if (gameSessionTime >= gameData.SessionTimeSeconds)
        {
            GameVictory();
        }
    }
    private void SpawnEnemy()
    {
        Character enemy = characterFactory.GetCharacter(CharacterType.EnemyCharacter);
        Vector3 playerPosition = characterFactory.Player.transform.position;
        enemy.transform.position = new Vector3(playerPosition.x + GetOffset(), 0, playerPosition.z + GetOffset());
        enemy.gameObject.SetActive(true);
        enemy.Initialize();
        enemy.LifeComponent = new LifeComponent(enemy.CharacterConfig.maxHealth);
        enemy.LifeComponent.OnCharacterDeath += CharacterDeathHandler;

        float GetOffset()
        {
            bool isPlus = Random.Range(0, 100) % 2 == 0;
            float offset = Random.Range(gameData.MinSpawnOffset, gameData.MaxSpawnOffset);
            return (isPlus) ? offset : (-1 * offset);
        }
    }

    private void CharacterDeathHandler(Character deathCharacter)
    {
        switch (deathCharacter.CharacterType)
        {
            case CharacterType.AllyCharacter:
                GameOver();
                break;

            case CharacterType.EnemyCharacter:
                //scoreSystem.AddScore(deathCharacter.CharacterData.ScoreCost);
                break;
        }

        deathCharacter.gameObject.SetActive(false);
        characterFactory.ReturnCharacter(deathCharacter);

        deathCharacter.LifeComponent.OnCharacterDeath -= CharacterDeathHandler;
    }

    private void GameVictory()
    {
        Debug.Log("You Won!");
        isGameActive = false;
        scoreSystem.EndGame();
    }

    public void GameOver()
    {
        Debug.Log("You Lost:(");
        isGameActive = false;
        scoreSystem.EndGame();
    }
}