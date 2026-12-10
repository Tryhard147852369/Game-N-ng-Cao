using UnityEngine;
using UnityEngine.UI; // Thêm thư viện UI

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 200f;
    public float currentHealth;
    private bool isDead;

    [Header("--- UI THANH MÁU ---")]
    public Slider healthSlider; // Kéo HealthBar (Slider) vào đây

    void Start()
    {
        currentHealth = maxHealth;
        isDead = false;
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

public void Heal(float amount)
    {
        if (currentHealth >= maxHealth || amount <= 0f) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        UpdateHealthUI();
        FlashHealingEdges();
        GameSoundEffects.PlayHealing(transform.position);

        Debug.Log($"<color=green>[HEAL]</color> Hồi {amount} máu! Hiện tại: {Mathf.CeilToInt(currentHealth)}/{maxHealth}");
    }

public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f) return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);
        UpdateHealthUI();
        FlashScreenEdges();
        Debug.Log("Player bị đánh! Máu còn lại: " + Mathf.CeilToInt(currentHealth));

        if (currentHealth <= 0f) Die();
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        Debug.Log("Player đã chết!");
        StopPlayerControls();
    }

    private void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }
    }

private void FlashScreenEdges()
    {
        GetScreenFlash().Flash();
    }

    private void FlashHealingEdges()
    {
        GetScreenFlash().FlashHealing();
    }

    private PlayerDamageFlash GetScreenFlash()
    {
        PlayerDamageFlash flash = GetComponent<PlayerDamageFlash>();
        if (flash == null) flash = gameObject.AddComponent<PlayerDamageFlash>();
        return flash;
    }



    private void StopPlayerControls()
    {
        DisableControl(GetComponent<PlayerMovement>());
        DisableControl(GetComponent<MouseMovement>());
        DisableControl(GetComponent<PlayerAttack>());
        DisableControl(GetComponent<PlayerInteraction>());
        DisableControl(GetComponent<PlayerStamina>());
        DisableControl(GetComponent<ToggleUI>());
        DisableControl(GetComponentInChildren<HotbarWeaponController>());

        CharacterController controller = GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;
    }


    private void DisableControl(Behaviour control)
    {
        if (control != null) control.enabled = false;
    }
}
