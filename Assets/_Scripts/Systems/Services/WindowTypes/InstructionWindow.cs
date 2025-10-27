using UnityEngine;
using UnityEngine.UI;

public class InstructionWindow : Window
{
    [SerializeField] private Button continueButton;
    public override void Initialize()
    {
        continueButton.onClick.AddListener(ContinueHandler);
    }
    
    protected override void OpenStart()
    {
        base.OpenStart();
        OpenEnd();
    }

    protected override void OpenEnd()
    {
        base.OpenEnd();
        continueButton.interactable = true;
        Time.timeScale = 0;
    }

    protected override void CloseStart()
    {
        base.CloseStart();
        CloseEnd();
    }

    protected override void CloseEnd()
    {
        continueButton.interactable = false;
        Time.timeScale = 1;
    }
    
    private void ContinueHandler()
    {
        Hide(false);
    }
}
