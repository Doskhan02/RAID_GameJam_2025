using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CharacterFactory : MonoBehaviour
{
    [SerializeField] private Character playerCharacterPrefab;
    [SerializeField] private Character[] enemyCharacterPrefabs;
    [SerializeField] private Character allyCharacterPrefab;

    // Используем составной ключ: (CharacterType, int index)
    private Dictionary<(CharacterType type, int index), Queue<Character>> disabledCharacters
        = new Dictionary<(CharacterType type, int index), Queue<Character>>();

    private List<Character> activeCharacters = new List<Character>();

    public Character Player { get; private set; }
    public Character Boss { get; private set; }
    public List<Character> ActiveCharacters => activeCharacters;

    // Обычный метод для не-вражеских типов
    public Character GetCharacter(CharacterType type, Vector3 position, Quaternion rotation)
    {
        if (type == CharacterType.EnemyCharacter)
        {
            Debug.LogError("Use GetEnemyCharacter(int index) for enemies.");
            return null;
        }

        return GetCharacterInternal(type, -1, position, rotation);
    }

    // Специальный метод для врагов по индексу
    public Character GetEnemyCharacter(int index, Vector3 position, Quaternion rotation)
    {
        if (index < 0 || index >= enemyCharacterPrefabs.Length)
        {
            Debug.LogError($"Enemy index {index} is out of range. Max: {enemyCharacterPrefabs.Length - 1}");
            return null;
        }

        return GetCharacterInternal(CharacterType.EnemyCharacter, index, position, rotation);
    }

    private Character GetCharacterInternal(CharacterType type, int index, Vector3 position, Quaternion rotation)
    {
        var key = (type, index);
        Character character = null;

        if (disabledCharacters.TryGetValue(key, out var pool) && pool.Count > 0)
        {
            character = pool.Dequeue();
            character.transform.position = position;
            character.transform.rotation = rotation;
        }

        if (character == null)
        {
            character = InstantiateCharacter(type, index, position, rotation);
            if (character == null) return null;
        }

        activeCharacters.Add(character);
        // Опционально: сохраните индекс в самом Character, если нужно
        return character;
    }

    public void ReturnCharacter(Character character)
    {
        int index = -1;

        if (character.CharacterType == CharacterType.EnemyCharacter)
        {
            if (character is EnemyCharacter { PrefabIndex: >= 0 } enemy)
            {
                index = enemy.PrefabIndex;
                character.DeInitialize();
            }
            else
            {
                Debug.LogWarning("Returning enemy without known index. Cannot pool correctly.");
                // Или уничтожить, или вернуть в общий пул, если есть
                // Для простоты, уничтожим, если индекс неизвестен и это не Player/Ally
                if (character.CharacterType != CharacterType.Player && character.CharacterType != CharacterType.AllyCharacter)
                {
                     Destroy(character.gameObject);
                     activeCharacters.Remove(character);
                     return;
                }
            }
        }

        // --- НОВЫЙ КОД для Player и AllyCharacter ---
        if (character.CharacterType == CharacterType.Player || character.CharacterType == CharacterType.AllyCharacter)
        {
            // 1. Удалить из ActiveCharacters
            activeCharacters.Remove(character);

            // 2. Попытаться удалить из пула disabledCharacters (если он там есть)
            // Это может произойти, если CleanUp поместил его туда до этого.
            var key = (character.CharacterType, index); // index будет -1 для Player и Ally
            if (disabledCharacters.TryGetValue(key, out var pool))
            {
                // Найти и удалить конкретный экземпляр из пула
                // Это неэффективно (O(n)), но должно происходить редко для Player/Ally
                pool = new Queue<Character>(pool.Where(c => c != character));
                disabledCharacters[key] = pool; // Перезаписываем очередь без этого экземпляра
            }

            // 3. Уничтожить GameObject
            Destroy(character.gameObject);

            // 4. Сбросить ссылки в CharacterFactory, если это текущий Player/Boss
            if (character.CharacterType == CharacterType.Player && Player == character)
            {
                Player = null;
            }
            if (character.CharacterType == CharacterType.AllyCharacter && Boss == character)
            {
                Boss = null;
            }

            // 5. Не добавляем в пул
            return;
        }
        // --- КОНЕЦ НОВОГО КОДА ---

        // --- СТАРЫЙ КОД для EnemyCharacter ---
        var key_enemy = (character.CharacterType, index);

        if (!disabledCharacters.ContainsKey(key_enemy))
        {
            disabledCharacters[key_enemy] = new Queue<Character>();
        }

        disabledCharacters[key_enemy].Enqueue(character);
        activeCharacters.Remove(character);
    }

    private Character InstantiateCharacter(CharacterType type, int index, Vector3 position, Quaternion rotation)
    {
        Character character = null;

        switch (type)
        {
            case CharacterType.Player:
                character = Instantiate(playerCharacterPrefab,  position, rotation);
                Player = character;
                break;

            case CharacterType.EnemyCharacter:
                character = Instantiate(enemyCharacterPrefabs[index], position, rotation);
                // Сохраняем индекс в самом объекте для последующего возврата
                if (character is EnemyCharacter enemy)
                {
                    enemy.PrefabIndex = index;
                }
                else
                {
                    Debug.LogWarning("EnemyCharacter prefab should derive from EnemyCharacter class to store PrefabIndex.");
                }
                break;

            case CharacterType.AllyCharacter:
                character = Instantiate(allyCharacterPrefab, position, rotation);
                Boss = character;
                break;

            default:
                Debug.LogError("Unknown character type: " + type);
                break;
        }
        
        character?.transform.SetParent(transform);
        
        return character;
    }

    private void OnDestroy()
    {
        activeCharacters.Clear();
        disabledCharacters.Clear();
    }
}