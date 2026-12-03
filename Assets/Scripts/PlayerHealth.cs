using UnityEngine;
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invincibleTime = 1f;
    private int currentHealth;
    private float lastHitTime = -999f;
    void Start()
    {
        currentHealth = maxHealth;
        GameManager.Instance.UpdateHealth(currentHealth);
    }
    public void TakeDamage(int amount)
    {
        if (Time.time < lastHitTime + invincibleTime) return;
        lastHitTime = Time.time;
        currentHealth -= amount;
        if (currentHealth < 0)
        {
            currentHealth = 0;
        }
        GameManager.Instance.UpdateHealth(currentHealth);
        if (currentHealth == 0)
        {
            GameManager.Instance.LoseGame(); // turned off until Step 6
        }
    }
}