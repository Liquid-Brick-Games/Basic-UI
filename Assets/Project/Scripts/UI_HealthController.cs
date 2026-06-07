using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class UI_HealthController : MonoBehaviour
{
    [Header("Links on components")]
    [SerializeField] private EnemyHealth enemyHealth;

    [Header("Health")]
    [SerializeField] private Image healthFillImage;
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Buttons")]
    [SerializeField] private Button damageButton;
    [SerializeField] private Button restoreButton;
    [SerializeField] private Button resetButton;

    [Header("Victory")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private Button restartButton;

    [Header("Stats")]
    [SerializeField] private int damageValue = 20;
    [SerializeField] private int restoreValue = 15;

    private InputActions inputActions;

    private void Awake()
    {
        inputActions = new InputActions();
    }

    private void OnEnable()
    {
        inputActions.Enemy.Enable();

        enemyHealth.OnHealthChanged += UpdateHealthUI;
        enemyHealth.OnDeath += HandleDeath;

        damageButton.onClick.AddListener(OnDamageClick);
        restoreButton.onClick.AddListener(OnHealClick);
        resetButton.onClick.AddListener(OnResetClick);
        restartButton.onClick.AddListener(OnRestartClick);
    }

    private void OnDisable()
    {
        enemyHealth.OnHealthChanged -= UpdateHealthUI;
        enemyHealth.OnDeath -= HandleDeath;

        damageButton.onClick.RemoveListener(OnDamageClick);
        restoreButton.onClick.RemoveListener(OnHealClick);
        resetButton.onClick.RemoveListener(OnResetClick);
        restartButton.onClick.RemoveListener(OnRestartClick);

        inputActions.Enemy.Disable();
    }

    private void Update()
    {
        inputActions.Enemy.Damage.performed += OnDamagePerformed;
        inputActions.Enemy.Restore.performed += OnRestorePerformed;
        inputActions.Enemy.Reset.performed += OnResetPerformed;
    }

    private void OnDamagePerformed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        OnDamageClick();
    }

    private void OnRestorePerformed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        OnHealClick();
    }

    private void OnResetPerformed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        OnResetClick();
    }

    private void UpdateHealthUI(int currentHealth, int maxHealth)
    {
        float fillRatio = (float)currentHealth / maxHealth;
        healthFillImage.fillAmount = fillRatio;

        Debug.Log("UPDATE HEALTH" + "|" + currentHealth + "|" + maxHealth + "|" + fillRatio);
        healthText.text = $"{currentHealth} / {maxHealth}";
    }

    private void HandleDeath()
    {
        victoryPanel.SetActive(true);
        ToggleControlButtons(false);
    }

    private void OnDamageClick() => enemyHealth.TakeDamage(damageValue);
    private void OnHealClick() => enemyHealth.Heal(restoreValue);
    private void OnResetClick() => enemyHealth.ResetHealth();

    private void OnRestartClick()
    {
        victoryPanel.SetActive(false);
        ToggleControlButtons(true);
        enemyHealth.ResetHealth();
    }

    private void ToggleControlButtons(bool state)
    {
        damageButton.interactable = state;
        restoreButton.interactable = state;
        resetButton.interactable = state;
    }

}
