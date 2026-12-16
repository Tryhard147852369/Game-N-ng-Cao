using UnityEngine;

// Dùng chung vùng ngắm với HUD để mở cửa dễ hơn.
public class KeyDoorOpener : MonoBehaviour
{
    public string keyID = "Key_01";
    public float interactDistance = 5.5f;

    private void Update()
    {
        if (Time.timeScale == 0f || Cursor.lockState != CursorLockMode.Locked || MouseMovement.CursorCapturedThisFrame)
            return;
        if (Input.GetMouseButtonDown(1) && IsThisKeyEquipped())
            TryUnlockDoor();
    }

    private bool IsThisKeyEquipped()
    {
        InventoryManager inventory = InventoryManager.Instance;
        InventorySlotUI slot = inventory != null ? inventory.GetCurrentEquippedSlot() : null;
        return slot != null && slot.item != null && string.Equals(
            Normalize(slot.item.itemName), Normalize(keyID), System.StringComparison.OrdinalIgnoreCase);
    }

    private static string Normalize(string value)
    {
        return (value ?? "").Replace("_Data", "").Replace("_Item", "").Replace("_", "").Replace("-", "").Trim();
    }

    private void TryUnlockDoor()
    {
        DoorController door = DoorController.FindTarget(Camera.main, interactDistance);
        if (door != null) door.TryOpenDoor();
    }
}
