using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Quản lý ô đồ, trang bị trên tay và tiến trình ăn/uống.
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("Kho đồ và thanh phím 1, 2, 3")]
    public Transform itemGrid;
    public Transform hotbarGrid;
    public Transform rightHand;
    public List<InventorySlotUI> slots = new List<InventorySlotUI>();
    private int currentEquippedIndex = -1;
    private InventorySlotUI[] hotbarSlots;
    private PlayerHealth playerHealth;
    private Coroutine activeConsumeCoroutine;
    private InventorySlotUI activeConsumeSlot;
    private ItemData activeConsumeItem;
    private GameObject activeConsumableInHand;
    private System.Action onActiveConsumeBuff;
    public int CurrentEquippedIndex => currentEquippedIndex;
    public bool IsConsuming => activeConsumeItem != null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        playerHealth = FindAnyObjectByType<PlayerHealth>();
    }

    private void Start()
    {
        RefreshSlotList();
        HideAllWeaponsInHand();
        UpdateAllSlotDurability();
        EquipWeaponFromHotbar(0);
    }

    private void Update()
    {
        if (Time.timeScale == 0f || (playerHealth != null && playerHealth.currentHealth <= 0f))
            return;
        if (Input.GetKeyDown(KeyCode.Alpha1))
            EquipWeaponFromHotbar(0);
        if (Input.GetKeyDown(KeyCode.Alpha2))
            EquipWeaponFromHotbar(1);
        if (Input.GetKeyDown(KeyCode.Alpha3))
            EquipWeaponFromHotbar(2);
    }

    public void RefreshSlotList()
    {
        slots.Clear();
        hotbarSlots = hotbarGrid != null ? hotbarGrid.GetComponentsInChildren<InventorySlotUI>(true) : new InventorySlotUI[0];
        slots.AddRange(hotbarSlots);
        if (itemGrid != null)
            foreach (var slot in itemGrid.GetComponentsInChildren<InventorySlotUI>(true))
                if (!slots.Contains(slot))
                    slots.Add(slot);
    }

    public InventorySlotUI GetCurrentEquippedSlot()
    {
        if (hotbarSlots == null)
            RefreshSlotList();
        return currentEquippedIndex >= 0 && currentEquippedIndex < hotbarSlots.Length ? hotbarSlots[currentEquippedIndex] : null;
    }

    public void EquipWeaponFromHotbar(int hotbarIndex)
    {
        if (hotbarSlots == null)
            RefreshSlotList();
        if (hotbarIndex < 0 || hotbarIndex >= hotbarSlots.Length)
            return;
        FinishConsumeImmediately();
        bool sameSlot = currentEquippedIndex == hotbarIndex;
        HideAllWeaponsInHand();
        if (sameSlot)
            return;
        var slot = hotbarSlots[hotbarIndex];
        if (slot == null || slot.item == null)
            return;
        GameObject model = FindWeaponInHand(slot.item.itemName);
        if (model == null)
            return;
        model.SetActive(true);
        currentEquippedIndex = hotbarIndex;
        UpdateAllSlotDurability();
    }

    public void HideAllWeaponsInHand()
    {
        currentEquippedIndex = -1;
        if (rightHand == null)
            return;
        foreach (Transform child in rightHand)
            child.gameObject.SetActive(false);
    }

    public GameObject FindWeaponInHand(string itemName)
    {
        if (rightHand == null || string.IsNullOrEmpty(itemName))
            return null;
        foreach (Transform child in rightHand)
        {
            WeaponData weapon = child.GetComponent<WeaponData>();
            if ((weapon != null && IsNameMatching(weapon.weaponName, itemName)) || IsNameMatching(child.name, itemName))
                return child.gameObject;
        }

        return null;
    }

    private bool IsNameMatching(string first, string second)
    {
        if (string.IsNullOrEmpty(first) || string.IsNullOrEmpty(second))
            return false;
        first = first.ToLowerInvariant().Replace("_", "").Trim();
        second = second.ToLowerInvariant().Replace("_", "").Trim();
        // Mỗi chìa mở cửa riêng, không bỏ số trong tên chìa.
        if (first.StartsWith("key") || second.StartsWith("key"))
            return first == second;
        first = first.Replace("data", "").Replace("01", "").Replace("05", "");
        second = second.Replace("data", "").Replace("01", "").Replace("05", "");
        return first.Length > 0 && second.Length > 0 && (first.Contains(second) || second.Contains(first));
    }

    public bool AddItem(ItemData item, int amount = 1)
    {
        if (item == null || amount <= 0 || item.maxStack <= 0)
            return false;
        RefreshSlotList();
        // Nhận cả chồng hoặc không nhận, tránh mất phần dư khi xóa vật dưới đất.
        if (GetFreeSpace(item) < amount)
            return false;
        int remaining = FillExistingStacks(item, amount);
        foreach (var slot in slots)
        {
            if (remaining == 0)
                break;
            if (slot == null || slot.item != null)
                continue;
            int count = Mathf.Min(remaining, item.maxStack);
            slot.SetItem(item, count);
            remaining -= count;
            ResetWeaponDurability(item);
        }

        UpdateAllSlotDurability();
        if (currentEquippedIndex == -1)
            EquipWeaponFromHotbar(0);
        return true;
    }

    private int GetFreeSpace(ItemData item)
    {
        int space = 0;
        foreach (var slot in slots)
        {
            if (slot == null)
                continue;
            if (slot.item == null)
                space += item.maxStack;
            else if (slot.item == item)
                space += Mathf.Max(0, item.maxStack - slot.count);
        }

        return space;
    }

    private int FillExistingStacks(ItemData item, int remaining)
    {
        foreach (var slot in slots)
        {
            if (remaining == 0)
                break;
            if (slot == null || slot.item != item)
                continue;
            int added = Mathf.Min(remaining, Mathf.Max(0, item.maxStack - slot.count));
            slot.SetItem(item, slot.count + added);
            remaining -= added;
        }

        return remaining;
    }

    private void ResetWeaponDurability(ItemData item)
    {
        if (item.itemType != ItemType.Weapon)
            return;
        GameObject model = FindWeaponInHand(item.itemName);
        if (model != null && model.TryGetComponent(out WeaponData weapon))
            weapon.ResetDurability();
    }

    public void UpdateAllSlotDurability()
    {
        foreach (var slot in slots)
            if (slot != null)
                slot.ShowWeaponDurability();
    }

    public void UpdateWeaponDurabilityUI(string weaponName, int current, int maximum)
    {
        foreach (var slot in slots)
            if (slot != null && slot.item != null && IsNameMatching(slot.item.itemName, weaponName))
                slot.UpdateDurabilityUI(current, maximum);
    }

    public void RemoveWeaponFromInventory(string weaponName)
    {
        RemoveWeapon(weaponName, false);
    }

    public void RemoveExactWeaponFromInventory(string weaponName)
    {
        RemoveWeapon(weaponName, true);
    }

    private void RemoveWeapon(string weaponName, bool exact)
    {
        foreach (var slot in slots)
        {
            if (slot == null || slot.item == null || slot.item.itemType != ItemType.Weapon)
                continue;
            bool matches = exact ? string.Equals(slot.item.itemName, weaponName, System.StringComparison.OrdinalIgnoreCase) : IsNameMatching(slot.item.itemName, weaponName);
            if (!matches)
                continue;
            slot.ClearSlot();
            break;
        }

        HideAllWeaponsInHand();
    }

    public void TransferItemSlot(InventorySlotUI source)
    {
        FinishConsumeImmediately();
        if (source == null || source.item == null)
            return;
        Transform target = source.transform.IsChildOf(hotbarGrid) ? itemGrid : hotbarGrid;
        if (target == null)
            return;
        foreach (var slot in target.GetComponentsInChildren<InventorySlotUI>(true))
        {
            if (slot.item != null)
                continue;
            slot.SetItem(source.item, source.count);
            source.ClearSlot();
            HideAllWeaponsInHand();
            UpdateAllSlotDurability();
            return;
        }
    }

    public void StartConsumeItem(InventorySlotUI sourceSlot, float duration = 1.5f, System.Action customBuffAction = null)
    {
        FinishConsumeImmediately();
        if (sourceSlot == null || sourceSlot.item == null || sourceSlot.count <= 0)
            return;
        activeConsumeSlot = sourceSlot;
        activeConsumeItem = sourceSlot.item;
        onActiveConsumeBuff = customBuffAction;
        activeConsumableInHand = FindWeaponInHand(activeConsumeItem.itemName);
        if (activeConsumableInHand != null)
            activeConsumableInHand.SetActive(true);
        activeConsumeCoroutine = StartCoroutine(ConsumeRoutine(Mathf.Max(0.01f, duration)));
    }

    private IEnumerator ConsumeRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);
        FinishConsumeImmediately();
    }

    // Hoàn thành đúng một lần, dù đổi ô hoặc animation cùng báo kết thúc.
    public void FinishConsumeImmediately()
    {
        if (!IsConsuming)
            return;
        if (activeConsumeCoroutine != null)
            StopCoroutine(activeConsumeCoroutine);
        var slot = activeConsumeSlot;
        var item = activeConsumeItem;
        var model = activeConsumableInHand;
        var buff = onActiveConsumeBuff;
        ClearConsumeState();
        if (slot != null && slot.item == item && slot.count > 0)
        {
            if (buff != null)
                buff();
            else
                ApplyConsumableEffect(item);
            slot.DeductCount(1);
        }

        if (model != null)
        {
            if (model.TryGetComponent(out DrinkAnimation animation))
                animation.ResetToOriginalPosition();
            model.SetActive(false);
        }
    }

    private void ClearConsumeState()
    {
        activeConsumeCoroutine = null;
        activeConsumeSlot = null;
        activeConsumeItem = null;
        activeConsumableInHand = null;
        onActiveConsumeBuff = null;
    }

    public void ApplyConsumableEffect(ItemData item)
    {
        if (item == null)
            return;
        GameObject model = FindWeaponInHand(item.itemName);
        // Dùng cùng thông số khi ăn/uống trên tay hoặc trực tiếp trong Balo.
        if (model != null && model.TryGetComponent(out WaterConsumable water))
        {
            water.ApplyEffect();
            return;
        }

        if (model != null && model.TryGetComponent(out FoodConsumable food))
        {
            food.ApplyEffect();
            return;
        }

        float heal = item.itemName == "MidKit_01" ? 100f : item.itemName == "Apple" || item.itemName == "Food_apple" ? 50f : 20f;
        if (playerHealth != null)
            playerHealth.Heal(heal);
    }

    public void DropItem(InventorySlotUI slot)
    {
        FinishConsumeImmediately();
        if (slot == null || slot.item == null || slot.item.itemPrefab == null)
            return;
        Transform view = Camera.main != null ? Camera.main.transform : transform;
        Vector3 position = view.position + view.forward;
        if (Physics.Raycast(view.position, view.forward, out RaycastHit hit, 1.2f))
            position = hit.point - view.forward * 0.2f;
        for (int i = 0; i < slot.count; i++)
            SpawnDroppedItem(slot.item, position, view.forward);
        slot.ClearSlot();
        HideAllWeaponsInHand();
    }

    private void SpawnDroppedItem(ItemData item, Vector3 position, Vector3 forward)
    {
        Vector3 offset = new Vector3(Random.Range(-0.15f, 0.15f), Random.Range(0f, 0.1f), Random.Range(-0.15f, 0.15f));
        GameObject dropped = Instantiate(item.itemPrefab, position + offset, Quaternion.identity);
        dropped.SetActive(true);
        RemoveHeldBehaviour(dropped.GetComponent<WaterConsumable>());
        RemoveHeldBehaviour(dropped.GetComponent<FoodConsumable>());
        RemoveHeldBehaviour(dropped.GetComponent<DrinkAnimation>());
        RemoveHeldBehaviour(dropped.GetComponent<WeaponSwing>());
        int layer = LayerMask.NameToLayer("Item");
        foreach (Transform child in dropped.GetComponentsInChildren<Transform>(true))
        {
            child.gameObject.tag = "Item";
            if (layer >= 0)
                child.gameObject.layer = layer;
        }

        PrepareDroppedPhysics(dropped, forward);
        var pickup = dropped.GetComponent<ItemPickup>() ?? dropped.AddComponent<ItemPickup>();
        pickup.itemData = item;
        pickup.amount = 1;
    }

    private void RemoveHeldBehaviour(Behaviour script)
    {
        if (script == null)
            return;
        script.enabled = false;
        Destroy(script);
    }

    private void PrepareDroppedPhysics(GameObject dropped, Vector3 forward)
    {
        var collider = dropped.GetComponentInChildren<Collider>() ?? dropped.AddComponent<BoxCollider>();
        collider.enabled = true;
        collider.isTrigger = false;
        foreach (var mesh in dropped.GetComponentsInChildren<MeshCollider>())
            mesh.convex = true;
        var body = dropped.GetComponent<Rigidbody>() ?? dropped.AddComponent<Rigidbody>();
        body.isKinematic = false;
        body.useGravity = true;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        Vector3 direction = forward + new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(0.1f, 0.3f), Random.Range(-0.2f, 0.2f));
        body.AddForce(direction.normalized * 0.8f, ForceMode.Impulse);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
