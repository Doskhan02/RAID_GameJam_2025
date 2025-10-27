using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuWindow : Window
{
    [SerializeField] private Button startGameButton;
    [SerializeField] private Button instructionsButton;

    public override void Initialize()
    {
        startGameButton.onClick.AddListener(StartGameHandler);
        instructionsButton.onClick.AddListener(() =>
            GameManager.Instance.WindowService.ShowWindow<InstructionWindow>(false));
    }

    protected override void OpenStart()
    {
        base.OpenStart();
        startGameButton.interactable = true;
        instructionsButton.interactable = true;
        OpenEnd();
    }

    protected override void CloseStart()
    {
        base.CloseStart();
        startGameButton.interactable = false;
        instructionsButton.interactable = false;
        CloseEnd();
    }

    private void StartGameHandler()
    {
        GameManager.Instance.StartGameCoroutine();
        Hide(false);
    }
}