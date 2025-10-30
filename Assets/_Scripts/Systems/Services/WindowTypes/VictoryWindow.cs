using IDosGames;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VictoryWindow : Window
{
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private Button continueButton;
    [SerializeField] private Catapult catapult;

    private int _currentShotAmount;

    private void Start()
    {
        catapult.OnInteractSuccess += () => _currentShotAmount++;
        ChangeTheScore(_currentShotAmount * 100);
    }
    
    public override void Initialize()
    {
        continueButton.onClick.AddListener(ContinueHandler);
    }
    
    protected override void OpenStart()
    {
        base.OpenStart();
        continueButton.interactable = true;
        ChangeTheScore(_currentShotAmount * 100);
    }

    protected override void CloseStart()
    {
        base.CloseStart();
        continueButton.interactable = false;
    }

    private void ChangeTheScore(int score)
    {
        finalScoreText.text = "Your Score:\n" + score;
        ClaimRewardSystem.ClaimCoinReward(score, 0);
    }

    private void ContinueHandler()
    {
        Hide(false);
        GameManager.Instance.WindowService.ShowWindow<MainMenuWindow>(true);
        _currentShotAmount = 0;
    }
}
