using UnityEngine;
using UnityEngine.EventSystems;


// Cho phép dùng chuột phải để mở cửa bằng chìa đang cầm.
public class KeyDoorOpener : MonoBehaviour
{
    [Header("Mã định danh chìa khóa này")]
    public string keyID = "Key_01";
    [Header("Khoảng cách mở cửa tối đa")]
    public float interactDistance = 5f;
private void Update()
    {
        bool canInteract = Time.timeScale != 0f && Cursor.lockState == CursorLockMode.Locked && !MouseMovement.CursorCapturedThisFrame;
        bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        if (!canInteract || overUI || !Input.GetMouseButtonDown(1) || !IsThisKeyEquipped())
            return;

        TryUnlockDoor();
    }

private bool IsThisKeyEquipped()
    {
        InventoryManager inventory = InventoryManager.Instance;
        if (inventory == null)
            return false;

        InventorySlotUI slot = inventory.GetCurrentEquippedSlot();
        if (slot == null || slot.item == null)
            return false;

return string.Equals(NormalizeKeyName(slot.item.itemName), NormalizeKeyName(keyID), System.StringComparison.OrdinalIgnoreCase);
    }

    private string NormalizeKeyName(string value)
    {
        return value.Replace("_Data", "").Replace("_Item", "").Replace("_", "").Replace("-", "").Trim();
    }


private void TryUnlockDoor()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null)
            return;

        Ray ray = mainCam.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        RaycastHit[] hits = Physics.RaycastAll(ray, interactDistance);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        Transform player = mainCam.transform.root;

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform == player || hit.transform.IsChildOf(player))
                continue;

            DoorController door = hit.collider.GetComponentInParent<DoorController>();
            if (door != null)
                door.TryOpenDoor();

            return;
        }
    }
}
