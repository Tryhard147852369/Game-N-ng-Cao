using UnityEngine;

// Nhặt đồ và hiện gợi ý tương tác trước camera.
public class PlayerInteraction : MonoBehaviour
{
    public Camera mainCamera;
    public float pickupDistance = 6f;
    public float pickupRadius = 0.7f;
    public KeyCode pickupKey = KeyCode.E;
    public InventoryManager inventoryManager;
    private DungeonLevelGoal levelGoal;
    private void Start()
    {
        levelGoal = FindAnyObjectByType<DungeonLevelGoal>();
        if (mainCamera == null)
            mainCamera = Camera.main;
        if (inventoryManager == null)
            inventoryManager = FindAnyObjectByType<InventoryManager>();
    }

    private void Update()
    {
        if (mainCamera == null || Time.timeScale == 0f || Cursor.lockState != CursorLockMode.Locked)
        {
            if (ItemNotification.Instance != null)
                ItemNotification.Instance.ClearHint();
            return;
        }

        ItemPickup target = FindPickupTarget();
        ShowInteractionHint(target);
        if (target == null || !Input.GetKeyDown(pickupKey))
            return;
        PlayerCharacterAnimation arms = GetComponent<PlayerCharacterAnimation>();
        if (arms != null)
            arms.PlayPickup();
        target.Pickup(inventoryManager);
    }

    // Ưu tiên thao tác cửa khi đang đứng trước cổng.
    private void ShowInteractionHint(ItemPickup item)
    {
        if (ItemNotification.Instance == null) return;
        string portal = levelGoal != null ? levelGoal.PortalHint() : string.Empty;
        DoorController door = DoorController.FindTarget(mainCamera);
        if (!string.IsNullOrEmpty(portal)) ItemNotification.Instance.ShowHint(portal);
        else if (door != null) ItemNotification.Instance.ShowHint(door.InteractionHint());
        else if (item != null) ItemNotification.Instance.ShowHint("Nhấn [" + pickupKey + "] để nhặt " + GetPickupDisplayName(item.itemData));
        else ItemNotification.Instance.ClearHint();
    }

    private string GetPickupDisplayName(ItemData item)
    {
        string name = item.itemName.ToLowerInvariant();
        if (name.Contains("flashlight")) return "ĐÈN PIN";
        if (name.Contains("water")) return "NƯỚC";
        if (name.Contains("midkit") || name.Contains("health")) return "MÁU";
        if (name.Contains("apple")) return "TÁO";
        if (name.Contains("axe")) return "RÌU";
        if (name.Contains("knife") || name.Contains("sword")) return "KIẾM";
        if (name.Contains("key"))
            return name.Contains("02") ? "CHÌA ĐẠI SẢNH II" : "CHÌA CỔNG I";
        return item.itemName.Replace("_", " ").ToUpperInvariant();
    }

    private ItemPickup FindPickupTarget()
    {
        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        float offset = Vector3.Distance(transform.position, mainCamera.transform.position);
        float reach = pickupDistance + Mathf.Max(0f, offset - 1.25f);
        var hits = Physics.SphereCastAll(ray, pickupRadius, reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
        ItemPickup target = null;
        Collider blocker = null;
        float itemDistance = float.PositiveInfinity, blockerDistance = float.PositiveInfinity;
        foreach (var hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
                continue;
            ItemPickup item = hit.collider.GetComponentInParent<ItemPickup>();
            if (item != null && item.itemData != null)
            {
                if (hit.distance < itemDistance)
                {
                    target = item;
                    itemDistance = hit.distance;
                }
            }
            else if (!hit.collider.isTrigger && hit.distance < blockerDistance)
            {
                blocker = hit.collider;
                blockerDistance = hit.distance;
            }
        }

        return target != null && (itemDistance <= blockerDistance + 0.5f || CanReachOverSupport(target, blocker)) ? target : null;
    }

    // Cho phép nhặt món đặt trên bàn hoặc trong chính rương đang nhìn.
    private bool CanReachOverSupport(ItemPickup item, Collider blocker)
    {
        if (blocker == null)
            return true;
        if (SitsOn(item, blocker))
            return true;
        ChestLootContents chest = item.GetComponentInParent<ChestLootContents>();
        return chest != null && (blocker is TerrainCollider || blocker.transform == chest.transform || blocker.transform.IsChildOf(chest.transform));
    }

    bool SitsOn(ItemPickup item, Collider blocker)
    {
        Collider itemCollider = item.GetComponent<Collider>();
        if (itemCollider == null)
            return false;
        Bounds itemBounds = itemCollider.bounds;
        Bounds blockerBounds = blocker.bounds;
        bool above = itemBounds.min.y >= blockerBounds.max.y - 0.15f;
        bool overlaps = itemBounds.min.x <= blockerBounds.max.x && itemBounds.max.x >= blockerBounds.min.x && itemBounds.min.z <= blockerBounds.max.z && itemBounds.max.z >= blockerBounds.min.z;
        return above && overlaps;
    }
}
