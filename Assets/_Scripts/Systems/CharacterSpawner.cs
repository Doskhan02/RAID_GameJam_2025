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
    public event Action<Character> OnEnemyDeath;

    public void SpawnCharacter(CharacterType characterType)
    {
        Character character = characterFactory.GetCharacter(characterType);
        
        switch (characterType)
        {
            case CharacterType.Player:
                character.transform.position = playerSpawnPoint.position;
                character.transform.rotation = playerSpawnPoint.rotation;
                break;
            case CharacterType.AllyCharacter:
                character.transform.position = bossSpawnPoint.position;
                character.transform.rotation = bossSpawnPoint.rotation;
                break;
            case CharacterType.EnemyCharacter:
                // Проверяем, что оба Transform заданы, чтобы избежать ошибок
                if (enemySpawnPointMin != null && enemySpawnPointMax != null)
                {
                    // Генерируем случайную позицию внутри квадрата/прямоугольника
                    float randomX = Random.Range(enemySpawnPointMin.position.x, enemySpawnPointMax.position.x);
                    float randomZ = Random.Range(enemySpawnPointMin.position.z, enemySpawnPointMax.position.z);
                    // Если вам нужно учитывать и ось Y, добавьте её так же
                    float randomY = enemySpawnPointMin.position.y;

                    character.transform.position = new Vector3(randomX, randomY, randomZ);
                }
                break;
            
        }

        character.gameObject.SetActive(true);
        character.Initialize();
        character.LifeComponent.OnCharacterDeath += CharacterDeathHandler;
    }

    public void SpawnEnemyCharacter(int index)
    {
        Character character = characterFactory.GetEnemyCharacter(index);
        if (enemySpawnPointMin != null && enemySpawnPointMax != null)
        {
            // Генерируем случайную позицию внутри квадрата/прямоугольника
            float randomX = Random.Range(enemySpawnPointMin.position.x, enemySpawnPointMax.position.x);
            float randomZ = Random.Range(enemySpawnPointMin.position.z, enemySpawnPointMax.position.z);
            // Если вам нужно учитывать и ось Y, добавьте её так же
            float randomY = enemySpawnPointMin.position.y;

            character.transform.position = new Vector3(randomX, randomY, randomZ);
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
                OnEnemyDeath?.Invoke(deathCharacter);
                break;
        }
        
        Debug.Log($"Returned: {deathCharacter.name}");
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
