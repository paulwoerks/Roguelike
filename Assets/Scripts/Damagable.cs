using UnityEngine;
using UnityEngine.Events;

public class Damagable : MonoBehaviour
{
    public int maxHealth;
    [SerializeField] HealthSO currentHealthSO;

    [Header("Broadcasting On")]
    [SerializeField] VoidEvent updateHealthUI = default;
    [SerializeField] VoidEvent deathEvent = default;

    [Header("Listening To")]
    [SerializeField] IntEvent restoreHealth = default;

    public bool GetHit { get; set; }
    public bool IsDead { get; set; }

    public event UnityAction<Transform> OnDie;

    private void OnEnable()
    {
        if (currentHealthSO == null)
            currentHealthSO = ScriptableObject.CreateInstance<HealthSO>();

        ResetHealth();

        if (restoreHealth != null) restoreHealth.Subscribe(Heal);
    }

    private void OnDisable()
    {
        if (restoreHealth != null) restoreHealth.Unsubscribe(Heal);
    }

    public void SetMaxHealth(int maxHealth)
    {
        this.maxHealth = maxHealth;
        currentHealthSO.SetMaxHealth(maxHealth);
    }

    public void ResetHealth()
    {
        currentHealthSO.SetMaxHealth(maxHealth);
        currentHealthSO.SetCurrentHealth(maxHealth);
        IsDead = false;
    }

    public void InflictDamage(int damage)
    {
        if (IsDead) return;

        currentHealthSO.Damage(damage);

        if (updateHealthUI != null) updateHealthUI.Raise();

        GetHit = true;

        if (currentHealthSO.CurrentHealth <= 0)
        {
            IsDead = true;

            if (OnDie != null) OnDie.Invoke(transform);

            if (deathEvent != null) deathEvent.Raise();

            currentHealthSO.SetCurrentHealth(maxHealth);

            Despawn();
        }
    }

    void Despawn()
    {
        Pooler.Despawn(gameObject);
    }

    public void Heal(int health)
    {
        if (IsDead) return;

        currentHealthSO.Heal(health);
        if (updateHealthUI != null) updateHealthUI.Raise();
    }

    public void Kill()
    {
        InflictDamage(currentHealthSO.CurrentHealth);
    }

    public void Revive()
    {
        ResetHealth();
        if (updateHealthUI != null) updateHealthUI.Raise();
    }
}
