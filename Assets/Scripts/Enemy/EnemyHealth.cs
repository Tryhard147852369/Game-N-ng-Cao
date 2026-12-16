using UnityEngine;

// Máu quái thường; vẫn nhận đòn khi đang ngửi hoặc gầm.
public class EnemyHealth : MonoBehaviour
{
    [Header("--- CẤU HÌNH MÁU CREEP ---")]
    public float maxHealth = 50f;
    public float currentHealth = 50f;
    [Header("--- TRẠNG THÁI BẤT TỬ ---")]
    [Tooltip("Chỉ bật thủ công khi cần khóa sát thương.")]
    public bool isInvulnerable = false;
    private bool isDead = false;
    private void Start()
    {
        currentHealth = maxHealth;
        isDead = false;
    }

    private void OnEnable()
    {
        // Reset trạng thái khi Creep được bật lại (tái sinh / spawn lại)
        isDead = false;
        currentHealth = maxHealth;
        // Bật lại Collider khi tái sinh
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
        {
            col.enabled = true;
        }
    }

    public void TakeDamage(float damageAmount)
    {
        TryApplyDamage(damageAmount);
    }

    public bool TryApplyDamage(float damageAmount)
    {
        // Hoạt ảnh phát hiện người chơi không chặn đòn chém.
        if (isDead || isInvulnerable || damageAmount <= 0f)
            return false;
        currentHealth = Mathf.Max(0f, currentHealth - damageAmount);
        GameSoundEffects.PlayMonsterHit(transform.position);
        EnemyHitEffect.Flash(gameObject);
        if (currentHealth <= 0f)
            Die();
        return true;
    }

    public void Die()
    {
        if (isDead)
            return;
        isDead = true;
        currentHealth = 0;
        // Kích hoạt xử lý chết trên script EnemyFollow
        EnemyFollow followScript = GetComponent<EnemyFollow>();
        if (followScript == null)
            followScript = GetComponentInParent<EnemyFollow>();
        if (followScript != null)
        {
            followScript.TriggerDeath();
        }

        // Tắt toàn bộ Collider trên Creep để không cản đường Player khi đã chết
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }
    }
}
