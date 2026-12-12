using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public Camera mainCamera;
    public float pickupDistance = 6f;
    public float pickupRadius = 0.7f;
    public KeyCode pickupKey = KeyCode.E;
    public InventoryManager inventoryManager;

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (inventoryManager == null) inventoryManager = FindObjectOfType<InventoryManager>();
    }

    void Update()
    {
        if (mainCamera == null) return;

        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        float cameraOffset = Vector3.Distance(transform.position, mainCamera.transform.position);
        float reach = pickupDistance + Mathf.Max(0f, cameraOffset - 1.25f);
        RaycastHit[] hits = Physics.SphereCastAll(ray, pickupRadius, reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        ItemPickup targetItem = null;
        float itemDistance = float.MaxValue;
        float blockerDistance = float.MaxValue;
        Collider firstBlocker = null;

        foreach (RaycastHit hit in hits)
        {
            // Bỏ qua collider của người chơi, camera và vũ khí đang cầm.
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;

            ItemPickup item = hit.collider.GetComponentInParent<ItemPickup>();

            if (item != null && item.itemData != null)
            {
                if (targetItem == null) { targetItem = item; itemDistance = hit.distance; }
                continue;
            }

            if (firstBlocker == null)
            {
                blockerDistance = hit.distance;
                firstBlocker = hit.collider;
            }
        }

        // Cho phép nhặt đồ đang nằm trên vật cản mà không xuyên tường.
        bool sitsOnBlocker = targetItem != null && firstBlocker != null && SitsOn(targetItem, firstBlocker);
        bool chestBlocksItsLoot = false;
        bool terrainBlocksChestLoot = targetItem != null && firstBlocker is TerrainCollider &&
            targetItem.GetComponentInParent<ChestLootContents>() != null;
        if (targetItem != null && firstBlocker != null)
        {
            ChestLootContents chest = targetItem.GetComponentInParent<ChestLootContents>();
            chestBlocksItsLoot = chest != null &&
                (firstBlocker.transform == chest.transform || firstBlocker.transform.IsChildOf(chest.transform));
        }

        if (targetItem != null && (itemDistance <= blockerDistance + 0.5f || sitsOnBlocker || chestBlocksItsLoot || terrainBlocksChestLoot))
        {
            if (ItemNotification.Instance != null)
                ItemNotification.Instance.ShowHint("Nhấn [" + pickupKey + "] để nhặt " + targetItem.itemData.itemName);

            if (Input.GetKeyDown(pickupKey))
            {
                PlayerCharacterAnimation arms = GetComponent<PlayerCharacterAnimation>();
                if (arms != null) arms.PlayPickup();
                targetItem.Pickup(inventoryManager);
            }
            return;
        }

        // Tự động tắt chữ khi không nhìn vào đồ
        if (ItemNotification.Instance != null)
        {
            ItemNotification.Instance.ClearHint();
        }
    }

    bool SitsOn(ItemPickup item, Collider blocker)
    {
        Collider itemCollider = item.GetComponent<Collider>();
        if (itemCollider == null) return false;

        Bounds itemBounds = itemCollider.bounds;
        Bounds blockerBounds = blocker.bounds;
        bool above = itemBounds.min.y >= blockerBounds.max.y - 0.15f;
        bool overlaps = itemBounds.min.x <= blockerBounds.max.x && itemBounds.max.x >= blockerBounds.min.x &&
                        itemBounds.min.z <= blockerBounds.max.z && itemBounds.max.z >= blockerBounds.min.z;
        return above && overlaps;
    }
}
