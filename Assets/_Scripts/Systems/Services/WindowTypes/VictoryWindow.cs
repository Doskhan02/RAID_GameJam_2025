using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VictoryWindow : Window
{
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private Button continueButton;
    private void Start()
    {
        if (finalScoreText != null && GameManager.Instance.ScoreSystem != null)
            GameManager.Instance.ScoreSystem.OnScoreUpdate += OnScoreUpdate;
    }
    
    public override void Initialize()
    {
        continueButton.onClick.AddListener(ContinueHandler);
    }
    
    protected override void OpenStart()
    {
        base.OpenStart();
        continueButton.interactable = true;
    }

    protected override void CloseStart()
    {
        base.CloseStart();
        continueButton.interactable = false;
    }

    private void OnScoreUpdate(float score)
    {
        finalScoreText.text = "Your Score:\n" + score;
    }

    private void ContinueHandler()
    {
        Hide(false);
        GameManager.Instance.WindowService.ShowWindow<MainMenuWindow>(true);
    }
}
