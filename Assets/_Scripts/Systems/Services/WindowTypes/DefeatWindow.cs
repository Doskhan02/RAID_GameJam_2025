using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DefeatWindow : Window
{
    [SerializeField] private Button continueButton;
    [SerializeField] private Button restartButton;
    public override void Initialize()
    {
        continueButton.onClick.AddListener(ContinueHandler);
        restartButton.onClick.AddListener(RestartHandler);
    }
    
    protected override void OpenStart()
    {
        base.OpenStart();
        continueButton.interactable = true;
        restartButton.interactable = true;
    }

    protected override void CloseStart()
    {
        base.CloseStart();
        continueButton.interactable = false;
        restartButton.interactable = false;
    }
    
    private void ContinueHandler()
    {
        Hide(false);
        GameManager.Instance.WindowService.ShowWindow<MainMenuWindow>(true);
    }
    
    private void RestartHandler()
    {
        GameManager.Instance.Restart();
        Hide(false);
        GameManager.Instance.WindowService.ShowWindow<GameplayWindow> (false);
    }
    
}
