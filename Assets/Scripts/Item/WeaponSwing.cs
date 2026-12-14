using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Vung vũ khí và kiểm tra các quái trúng đòn.
public class WeaponSwing : MonoBehaviour
{
    [Header("--- KẾT NỐI UI KHO ĐỒ ---")]
    public GameObject inventoryPanel;
    [Header("--- CẤU HÌNH GÓC CHÉM ---")]
    public Vector3 windupRotation = new Vector3(-85f, 0f, 0f);
    public Vector3 slashRotation = new Vector3(65f, 0f, 0f);
    public Vector3 heldLocalPosition = new Vector3(0.28f, -0.3f, 0.65f);
    public float heldWindupAngle = -65f;
    public float heldStrikeAngle = 65f;
    public float lengthMultiplier = 1.12f;
    public float windupHeight = 0.2f;
    public float strikeDrop = 0.28f;
    public float returnDuration = 0.08f;
    [Header("--- CẤU HÌNH TỐC ĐỘ & TẦM ĐÁNH ---")]
    public float attackDuration = 0.2f;
    public float attackCooldown = 0.05f;
    [Header("--- VỊ TRÍ & BÁN KÍNH VÒNG QUÉT SÁT THƯƠNG ---")]
    public Vector3 hitOffset = new Vector3(0f, 0f, 0.5f);
    public float hitRange = 0.5f;
    public float damage = 25f;
    public bool IsAttacking { get; private set; } = false;

    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Vector3 originalScale;
    private bool isHeldWeapon;
    private bool canSwing = true;
    private Vector3 IdlePosition => originalPosition;

    private void Awake()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
        originalScale = transform.localScale;
        isHeldWeapon = transform.parent != null && transform.parent.name == "RightHand";
        WeaponData weaponData = GetComponent<WeaponData>();
        canSwing = weaponData != null && weaponData.damage > 0 && !gameObject.name.ToLowerInvariant().Contains("key");
        if (isHeldWeapon && canSwing)
        {
            originalPosition = Vector3.zero;
            // Giữ góc cầm đã căn trong Inspector.
            transform.localPosition = originalPosition;
            transform.localRotation = originalRotation;
            transform.localScale = new Vector3(originalScale.x, originalScale.y * lengthMultiplier, originalScale.z);
        }
    }

    private void OnEnable()
    {
        if (!canSwing)
            return;
        ResetPosition();
        IsAttacking = false;
    }

    private void Update()
    {
        if (!canSwing)
            return;
        if (inventoryPanel != null && inventoryPanel.activeSelf)
            return;
        if (Time.timeScale == 0f || Cursor.lockState != CursorLockMode.Locked || MouseMovement.CursorCapturedThisFrame)
            return;
        // Click chuột trái để chém
        if (Input.GetMouseButtonDown(0) && !IsAttacking)
        {
            StartCoroutine(SwingRoutine());
        }
    }

    private IEnumerator SwingRoutine()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
        originalScale = transform.localScale;
        IsAttacking = true;
        GameSoundEffects.PlaySwing(transform.position);
        float totalDuration = Mathf.Max(attackDuration, 0.3f);
        float raiseDuration = Mathf.Clamp(totalDuration * 0.4f, 0.08f, 0.16f);
        float strikeDuration = totalDuration - raiseDuration;
        Vector3 raisedPosition = IdlePosition + Vector3.up * windupHeight;
        Vector3 strikePosition = IdlePosition + Vector3.down * strikeDrop;
        Quaternion raisedRotation = GetSwingRotation(isHeldWeapon ? heldWindupAngle : windupRotation.x, windupRotation);
        Quaternion strikeRotation = GetSwingRotation(isHeldWeapon ? heldStrikeAngle : slashRotation.x, slashRotation);
        // Nhấc vũ khí lên rồi mới vung xuống tới điểm va chạm.
        yield return AnimateTo(raisedPosition, raisedRotation, raiseDuration);
        yield return AnimateTo(strikePosition, strikeRotation, strikeDuration);
        CheckHitEnemies();
        yield return new WaitForSeconds(attackCooldown);
        yield return AnimateTo(IdlePosition, originalRotation, returnDuration);
        IsAttacking = false;
    }

    private Quaternion GetSwingRotation(float heldAngle, Vector3 fallbackAngle)
    {
        if (isHeldWeapon)
        {
            return Quaternion.AngleAxis(heldAngle, Vector3.right) * originalRotation;
        }

        return originalRotation * Quaternion.Euler(fallbackAngle);
    }

    private IEnumerator AnimateTo(Vector3 targetPosition, Quaternion targetRotation, float duration)
    {
        Vector3 startPosition = transform.localPosition;
        Quaternion startRotation = transform.localRotation;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            transform.localPosition = Vector3.Lerp(startPosition, targetPosition, t);
            transform.localRotation = Quaternion.Slerp(startRotation, targetRotation, t);
            yield return null;
        }

        transform.localPosition = targetPosition;
        transform.localRotation = targetRotation;
    }

    private void CheckHitEnemies()
    {
        Vector3 center = transform.position + transform.TransformDirection(hitOffset);
        var colliders = Physics.OverlapSphere(center, hitRange, ~0, QueryTriggerInteraction.Collide);
        var hitEnemies = new HashSet<GameObject>();
        bool hitAny = false;
        foreach (var collider in colliders)
        {
            if (collider.CompareTag("Player") || collider.transform.IsChildOf(transform.root))
                continue;
            if (!TryDamageEnemy(collider, hitEnemies))
                continue;
            hitAny = true;
            ShowHitEffect(collider, center);
        }

        if (hitAny && TryGetComponent(out WeaponData weapon))
            weapon.UseDurability();
    }

    private bool TryDamageEnemy(Collider collider, HashSet<GameObject> hitEnemies)
    {
        EnemyHealth enemy = collider.GetComponentInParent<EnemyHealth>();
        if (enemy != null)
            return hitEnemies.Add(enemy.gameObject) && enemy.TryApplyDamage(damage);
        NewEnemyHealth boss = collider.GetComponentInParent<NewEnemyHealth>();
        return boss != null && hitEnemies.Add(boss.gameObject) && boss.TryApplyDamage(damage);
    }

    private void ShowHitEffect(Collider enemy, Vector3 attackCenter)
    {
        Vector3 point = enemy.ClosestPoint(attackCenter);
        Vector3 normal = (point - enemy.bounds.center).normalized;
        EnemyHitEffect.Play(point, normal);
    }

    public void ResetPosition()
    {
        if (!canSwing)
            return;
        transform.localPosition = IdlePosition;
        transform.localRotation = originalRotation;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 center = transform.position + transform.TransformDirection(hitOffset);
        Gizmos.DrawWireSphere(center, hitRange);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        ResetPosition();
        IsAttacking = false;
    }
}
