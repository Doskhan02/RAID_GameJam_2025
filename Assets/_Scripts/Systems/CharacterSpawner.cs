using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class CharacterSpawner : MonoBehaviour
{
    [SerializeField] private CharacterFactory characterFactory;

    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private Transform bossSpawnPoint;
    [SerializeField] private Transform enemySpawnPointMin;
    [SerializeField] private Transform enemySpawnPointMax;
    
    public event Action<Character> OnBossDeath;
    //public event Action<Character> OnPlayerDeath; //In current version player himself cannot die
    public event Action<Character, bool> OnEnemyDeath;

    public List<Character> GetAllActiveCharacters()
    {
        if(characterFactory == null) return null;
        List<Character> characters = new List<Character>();
        
        characters = characterFactory.ActiveCharacters;
        return characters;
    }

    public List<Character> GetActiveCharactersByType(CharacterType type)
    {
        if(characterFactory == null) return null;
        List<Character> characters = new List<Character>();

        foreach (Character character in characterFactory.ActiveCharacters)
        {
            if (character.CharacterType == type)
            {
                characters.Add(character);
            }
        }
        
        return characters;
    }

    public Character GetPlayerCharacter()
    {
        if (characterFactory == null) return null;
        return characterFactory.Player;
    }

    public Character GetBossCharacter()
    {
        if (characterFactory == null) return null;
        return characterFactory.Boss;
    }

    public void SpawnCharacter(CharacterType characterType)
    {
        Character character = null;
        
        switch (characterType)
        {
            case CharacterType.Player:
                character = characterFactory.GetCharacter(characterType, playerSpawnPoint.position, playerSpawnPoint.rotation);
                break;
            case CharacterType.AllyCharacter:
                character = characterFactory.GetCharacter(characterType, bossSpawnPoint.position, bossSpawnPoint.rotation);
                break;
            case CharacterType.EnemyCharacter:
                Debug.LogWarning($"Character type {characterType} is Enemy use special spawn method.");
                break;
        }
        
        if (character == null) return;
        character.gameObject.SetActive(true);
        character.Initialize();
        character.LifeComponent.OnCharacterDeath += CharacterDeathHandler;
    }

    public void SpawnEnemyCharacter(int index)
    {
        Character character = null;
        if (enemySpawnPointMin != null && enemySpawnPointMax != null)
        {
            // Генерируем случайную позицию внутри квадрата/прямоугольника
            float randomX = Random.Range(enemySpawnPointMin.position.x, enemySpawnPointMax.position.x);
            float randomZ = Random.Range(enemySpawnPointMin.position.z, enemySpawnPointMax.position.z);
            // Если вам нужно учитывать и ось Y, добавьте её так же
            float randomY = enemySpawnPointMin.position.y;

            character = characterFactory.GetEnemyCharacter(index, new Vector3(randomX, randomY, randomZ), Quaternion.identity);
            
            Debug.Log($"Enemy character spawned at {character.transform.position}");
        }
        else
        {
            character = characterFactory.GetEnemyCharacter(index, Vector3.zero, Quaternion.identity);
        }
        character.gameObject.SetActive(true);
        character.Initialize();
        character.LifeComponent.OnCharacterDeath += CharacterDeathHandler;
    }
    
    private void CharacterDeathHandler(Character deathCharacter)
    {
        deathCharacter.gameObject.SetActive(false);
        deathCharacter.LifeComponent.OnCharacterDeath -= CharacterDeathHandler;
        characterFactory.ReturnCharacter(deathCharacter);
        
        switch (deathCharacter.CharacterType)
        {
            case CharacterType.AllyCharacter:
                OnBossDeath?.Invoke(deathCharacter);
                break;

            case CharacterType.EnemyCharacter:
                EnemyDeathHandler(deathCharacter);
                break;
        }
        
        Debug.Log($"Returned: {deathCharacter.name}");
    }

    private void EnemyDeathHandler(Character deathCharacter)
    {
        bool anyEnemyAlive = false;
        foreach (var character in characterFactory.ActiveCharacters)
        {
            if (character.CharacterType == CharacterType.EnemyCharacter)
            {
                anyEnemyAlive = true;
                break;
            }
        }
        
        OnEnemyDeath?.Invoke(deathCharacter, anyEnemyAlive);
    }

    public IEnumerator CleanUp()
    {
        // Создаём копию списка, чтобы избежать модификации во время итерации
        var activeCharactersSnapshot = new List<Character>(characterFactory.ActiveCharacters);

        foreach (var character in activeCharactersSnapshot)
        {
            if (character != null && character.gameObject.activeInHierarchy)
            {
                CharacterDeathHandler(character);
            }
            yield return null; // опционально, если хотите фрейм-паузу
        }
    }
    private void OnDrawGizmosSelected()
    {
        // Показываем точку спауна игрока (зеленая сфера)
        if (playerSpawnPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(playerSpawnPoint.position, 0.25f); // Маленький размер 0.25
        }

        // Показываем точку спауна босса (синяя сфера)
        if (bossSpawnPoint != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(bossSpawnPoint.position, 0.25f); // Маленький размер 0.25
        }

        // Показываем квадрат (прямоугольник) для спауна врагов
        if (enemySpawnPointMin != null && enemySpawnPointMax != null)
        {
            Vector3 minPos = enemySpawnPointMin.position;
            Vector3 maxPos = enemySpawnPointMax.position;

            // Используем WireCube для отображения только границ
            Gizmos.color = Color.red; // Можно выбрать любой цвет, например, красный или желтый
            Gizmos.DrawWireCube(
                center: new Vector3((minPos.x + maxPos.x) / 2f, (minPos.y + maxPos.y) / 2f, (minPos.z + maxPos.z) / 2f),
                size: new Vector3(maxPos.x - minPos.x, maxPos.y - minPos.y, maxPos.z - minPos.z)
            );
        }
    }
}
