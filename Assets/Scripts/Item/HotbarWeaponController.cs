using UnityEngine;

// Nhận lệnh chọn ô hotbar và đồng bộ model đang cầm.
public class HotbarWeaponController : MonoBehaviour
{
    [Header("1. Danh sách 3 ô Slot trong InventoryPanel (1)")]
    public InventorySlotUI[] hotbarSlots; // Slot 0 = phím 1, Slot 1 = phím 2, Slot 2 = phím 3
    [Header("2. Danh sách các mô hình 3D vũ khí nằm trong RightHand")]
    public GameObject[] weapon3DModels;
    private int selectedIndex = 0; // Mặc định chọn ô phím 1 (Index 0)
    private void Update()
    {
        if (InventoryManager.Instance != null)
            selectedIndex = InventoryManager.Instance.CurrentEquippedIndex;
    }

    public void SelectHotbarSlot(int index)
    {
        if (index < 0 || index >= hotbarSlots.Length)
            return;
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.EquipWeaponFromHotbar(index);
            selectedIndex = InventoryManager.Instance.CurrentEquippedIndex;
            return;
        }

        if (selectedIndex == index)
        {
            HideAllWeapons();
            selectedIndex = -1;
            return;
        }

        selectedIndex = index;
        UpdateEquippedWeapon();
    }

    // --- HÀM TRỪ 1 SỐ LƯỢNG Ở Ô HOTBAR ĐANG CHỌN ---
    public bool DeductCurrentSlotCount(int amount = 1)
    {
        if (selectedIndex >= 0 && selectedIndex < hotbarSlots.Length)
        {
            InventorySlotUI slot = hotbarSlots[selectedIndex];
            if (slot != null)
            {
                // Trừ số lượng gián tiếp qua InventorySlotUI.DeductCount()
                return slot.DeductCount(amount);
            }
        }

        return true; // Trả về true nếu ô đã hết sạch hoặc không tìm thấy slot
    }

    public void ClearCurrentSlot()
    {
        if (selectedIndex >= 0 && selectedIndex < hotbarSlots.Length)
        {
            if (hotbarSlots[selectedIndex] != null)
            {
                hotbarSlots[selectedIndex].ClearSlot();
            }
        }
    }

    private void UpdateEquippedWeapon()
    {
        HideAllWeapons();
        if (selectedIndex < 0 || selectedIndex >= hotbarSlots.Length || weapon3DModels == null)
            return;
        var slot = hotbarSlots[selectedIndex];
        if (slot == null || slot.item == null)
            return;
        string name = CleanName(slot.item.name);
        foreach (var weapon in weapon3DModels)
        {
            if (weapon == null)
                continue;
            string weaponName = CleanName(weapon.name);
            bool matches = weaponName.StartsWith(name, System.StringComparison.OrdinalIgnoreCase) || name.StartsWith(weaponName, System.StringComparison.OrdinalIgnoreCase);
            weapon.SetActive(matches);
        }
    }

    private string CleanName(string value)
    {
        return value.Replace("_Data", "").Replace("_Item", "").Trim();
    }

    private void HideAllWeapons()
    {
        if (weapon3DModels == null)
            return;
        foreach (GameObject weapon in weapon3DModels)
        {
            if (weapon != null && weapon.activeSelf)
            {
                weapon.SetActive(false);
            }
        }
    }
}
