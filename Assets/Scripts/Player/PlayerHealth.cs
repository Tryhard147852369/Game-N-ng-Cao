using UnityEngine;
using UnityEngine.UI;

// Nhận sát thương, hồi máu và khóa điều khiển khi chết.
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
        if (isDead || currentHealth >= maxHealth || amount <= 0f)
            return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        UpdateHealthUI();
        FlashHealingEdges();
        GameSoundEffects.PlayHealing(transform.position);
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;
        currentHealth = Mathf.Max(0f, currentHealth - damage);
        UpdateHealthUI();
        FlashScreenEdges();
        if (currentHealth <= 0f)
            Die();
    }

private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        StopPlayerControls();

        // Màn 1 có bảng thua riêng; Màn 2 dùng bảng kết quả trong menu tạm dừng.
        if (FindAnyObjectByType<DungeonLevelGoal>() == null)
        {
            DungeonPauseMenu pauseMenu = FindAnyObjectByType<DungeonPauseMenu>();
            if (pauseMenu != null)
                pauseMenu.ShowResult(false);
        }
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
        if (flash == null)
            flash = gameObject.AddComponent<PlayerDamageFlash>();
        return flash;
    }

    private void StopPlayerControls()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.HideAllWeaponsInHand();
        DisableControl(GetComponent<PlayerCharacterAnimation>());
        DisableControl(GetComponent<PlayerMovement>());
        DisableControl(GetComponent<MouseMovement>());
        DisableControl(GetComponent<PlayerAttack>());
        DisableControl(GetComponent<PlayerInteraction>());
        DisableControl(GetComponent<PlayerStamina>());
        DisableControl(GetComponent<ToggleUI>());
        DisableControl(GetComponentInChildren<HotbarWeaponController>());
        CharacterController controller = GetComponent<CharacterController>();
        if (controller != null)
            controller.enabled = false;
    }

    private void DisableControl(Behaviour control)
    {
        if (control != null)
            control.enabled = false;
    }
}
