using UnityEngine;
using UnityEngine.UI;

public class GameplayWindow : Window
{
    [SerializeField] private Image healthBar;
    [SerializeField] private Button pauseButton;

    public override void Initialize()
    {
        healthBar.fillAmount = 1;
        pauseButton.onClick.AddListener(PauseHandler);
    }

    protected override void OpenStart()
    {
        base.OpenStart();
        healthBar.fillAmount = 1;
        if(GameManager.Instance.CharacterFactory.Boss != null)
            GameManager.Instance.CharacterFactory.Boss.LifeComponent.OnHealthChanged += OnCharacterHealthChanged;
        pauseButton.interactable = true;
    }

    protected override void CloseStart()
    {
        base.CloseStart();
        if(GameManager.Instance.CharacterFactory.Boss != null)
            GameManager.Instance.CharacterFactory.Boss.LifeComponent.OnHealthChanged -= OnCharacterHealthChanged;
        pauseButton.interactable = false;
    }

    private void OnCharacterHealthChanged(float maxHealth, float newHealth)
    {
        healthBar.fillAmount = newHealth / maxHealth;
    }

    private void PauseHandler()
    {
        GameManager.Instance.WindowService.ShowWindow<PauseWindow>(false);
    }
    
}
