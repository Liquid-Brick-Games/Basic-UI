using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour {
    public event Action<int, int> OnHealthChanged; //---- Объявляем событие для изменение здоровья
    public event Action OnDeath; //---- Объявляем событие для статуса смерти персонажа

    [SerializeField] private int maximumHealth = 100;
    private int currentHealth;
    public bool IsDead { get; private set; }

    private void Awake() {
        ResetHealth();
    }

    public void TakeDamage(int amount) {
        if (IsDead) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        OnHealthChanged?.Invoke(currentHealth, maximumHealth);

        if (currentHealth <= 0) {
            IsDead = true;
            OnDeath?.Invoke();
        }
    }

    public void Heal(int amount) {
        if (IsDead) return;

        currentHealth = Mathf.Min(maximumHealth, currentHealth + amount);
        OnHealthChanged?.Invoke(currentHealth, maximumHealth);
    }

    public void ResetHealth() {
        IsDead = false;
        currentHealth = maximumHealth;
        OnHealthChanged?.Invoke(currentHealth, maximumHealth);
    }
}
