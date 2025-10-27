using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PauseWindow : Window
{
    [SerializeField] private Button continueButton;
    public override void Initialize()
    {
        continueButton.onClick.AddListener(ContinueHandler);
    }
    
    protected override void OpenStart()
    {
        base.OpenStart();
        continueButton.interactable = true;
        Time.timeScale = 0;
    }

    protected override void CloseStart()
    {
        base.CloseStart();
        continueButton.interactable = false;
        Time.timeScale = 1;
    }
    
    private void ContinueHandler()
    {
        Hide(false);
    }
}
