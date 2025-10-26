using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterFactory : MonoBehaviour
{
    [SerializeField] private Character playerCharacterPrefab;
    [SerializeField] private Character enemyCharacterPrefab;
    [SerializeField] private Character allyCharacterPrefab;

    private Dictionary<CharacterType, Queue<Character>> disabledCharacters
        = new Dictionary<CharacterType, Queue<Character>>();

    private List<Character> activeCharacters = new List<Character>();


    public Character Player
    {
        get; private set;
    }

    public Character Boss
    {
        get; private set;
    }

    public List<Character> ActiveCharacters => activeCharacters;

    public Character GetCharacter(CharacterType type)
    {
        Character character = null;
        if (disabledCharacters.ContainsKey(type))
        {
            if (disabledCharacters[type].Count > 0)
            {
                character = disabledCharacters[type].Dequeue();
            }
        }
        else
        {
            disabledCharacters.Add(type, new Queue<Character>());
        }

        if (character == null)
        {
            character = InstantiateCharacter(type);
        }

        activeCharacters.Add(character);
        return character;
    }

    public void ReturnCharacter(Character character)
    {
        Queue<Character> characters = disabledCharacters[character.CharacterType];
        characters.Enqueue(character);

        activeCharacters.Remove(character);
    }
    private Character InstantiateCharacter(CharacterType type)
    {
        Character character = null;
        switch (type)
        {
            case CharacterType.Player:
                character = Instantiate(playerCharacterPrefab, null);
                Player = character;
                break;

            case CharacterType.EnemyCharacter:
                character = Instantiate(enemyCharacterPrefab, null);
                break;
            case CharacterType.AllyCharacter:
                character = Instantiate(allyCharacterPrefab, null);
                Boss  = character;
                break;

            default:
                Debug.LogError("Unknown character type: " + type);
                break;
        }
        return character;

    }

    private void OnDestroy()
    {
        activeCharacters.Clear();
    }
}