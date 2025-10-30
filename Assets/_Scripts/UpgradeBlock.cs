using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using IDosGames;

public class UpgradeBlock : MonoBehaviour
{
    [SerializeField] private Image fill;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private Cauldron cauldron;
    [SerializeField] private float baseStep;
    [SerializeField] private CharacterConfig playerConfig;

    [SerializeField] private float defaultMovementSpeed;
    [SerializeField] private float defaultCauldronTimer;
    [SerializeField] private int maxLevel;
    [SerializeField] private bool playerUpgrade;
    
    private int _currentLevel = 1;

    private void OnEnable()
    {
        for (var i = 0; i < maxLevel; i++)
        {
            if ($"{i}" == UserDataService.GetCachedCustomUserData(playerUpgrade ? "player_speed_level" : "cauldron_speed_level"))
            {
                _currentLevel = i;
            }
        }
    }
    
    
    public void Upgrade()
    {
        _currentLevel++;
        if (playerUpgrade)
        {
            UserDataService.UpdateCustomUserData("player_speed_level", _currentLevel);
            playerConfig.speed = defaultMovementSpeed + baseStep *  _currentLevel;
        }
        else
        {
            UserDataService.UpdateCustomUserData("cauldron_speed_level", _currentLevel);
            cauldron.mixTime = defaultCauldronTimer - baseStep *  _currentLevel;
        }
    }
}
