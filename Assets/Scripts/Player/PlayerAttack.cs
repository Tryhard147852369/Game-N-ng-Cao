using UnityEngine;
using UnityEngine.EventSystems;

// Đánh bằng raycast khi vũ khí không dùng WeaponSwing.
public class PlayerAttack : MonoBehaviour
{
    public float attackRange = 8f;
    public LayerMask enemyLayer;
    [Header("--- KẾT NỐI CONTROLLER & UI ---")]
    public HotbarWeaponController hotbarController;
    [Tooltip("Kéo InventoryPanel từ Canvas vào đây để khóa tấn công khi mở B")]
    public GameObject inventoryPanel;
    private Camera mainCam;
    void Start()
    {
        mainCam = Camera.main;
        if (mainCam == null)
        {
            mainCam = GetComponentInChildren<Camera>();
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;
        // 1. Kiểm tra nếu Bảng kho đồ (B) đang BẬT -> KHÔNG cho tấn công
        if (inventoryPanel != null && inventoryPanel.activeSelf)
            return;
        // 2. Kiểm tra nếu chuột đang bấm lên UI / Ô Slot -> KHÔNG cho tấn công
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
        if (Cursor.lockState != CursorLockMode.Locked || MouseMovement.CursorCapturedThisFrame)
            return;
        if (Input.GetMouseButtonDown(0))
        {
            WeaponData activeWeapon = GetActiveWeaponData();
            WeaponSwing swing = activeWeapon != null ? activeWeapon.GetComponent<WeaponSwing>() : null;
            if (activeWeapon != null && (swing == null || !swing.enabled))
                Attack();
        }
    }

    private void Attack()
    {
        WeaponData weapon = GetActiveWeaponData();
        if (mainCam == null || weapon == null || weapon.damage <= 0)
            return;
        Ray ray = mainCam.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        // Ray gặp tường trước thì không gây sát thương cho quái phía sau.
        if (!Physics.Raycast(ray, out RaycastHit hit, attackRange, ~0, QueryTriggerInteraction.Ignore))
            return;
        NewEnemyHealth boss = hit.collider.GetComponentInParent<NewEnemyHealth>();
        EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
        bool damaged = boss != null ? boss.TryApplyDamage(weapon.damage) : enemy != null && enemy.TryApplyDamage(weapon.damage);
        if (!damaged)
            return;
        EnemyHitEffect.Play(hit.point, hit.normal);
        weapon.UseDurability();
    }

    private WeaponData GetActiveWeaponData()
    {
        if (hotbarController == null || hotbarController.weapon3DModels == null)
            return null;
        foreach (GameObject item in hotbarController.weapon3DModels)
        {
            if (item == null || !item.activeSelf || item.name.IndexOf("Key", System.StringComparison.OrdinalIgnoreCase) >= 0)
                continue;
            WeaponData weapon = item.GetComponent<WeaponData>();
            if (weapon != null && weapon.damage > 0)
                return weapon;
        }

        return null;
    }

    // HIỂN THỊ PHẠM VI ĐÁNH TRONG CỬA SỔ SCENE
    // HIỂN THỊ CHỈ 1 ĐƯỜNG TẦM ĐÁNH THẲNG (HƯỚNG Y/FORWARD)
    private void OnDrawGizmosSelected()
    {
        Camera cam = mainCam != null ? mainCam : Camera.main;
        if (cam == null)
            cam = GetComponentInChildren<Camera>();
        if (cam != null)
        {
            // Chỉ vẽ đúng 1 đường thẳng chỉ tầm đánh từ Camera ra trước
            Gizmos.color = Color.red;
            Gizmos.DrawRay(cam.transform.position, cam.transform.forward * attackRange);
        }
    }
}
