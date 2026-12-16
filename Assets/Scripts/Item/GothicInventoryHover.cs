using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
// Làm sáng viền ô đồ khi rê chuột.
public sealed class GothicInventoryHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private GothicInventoryGraphic frame;
    private bool hovered;
    private InventorySlotUI slot;
    private void Awake()
    {
        slot = GetComponent<InventorySlotUI>();
        if (frame == null)
            frame = GetComponentInChildren<GothicInventoryGraphic>(true);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovered = false;
    }

    private void Update()
    {
        if (frame == null)
            return;
        // Giữ viền sáng ở ô đang cầm, kể cả khi đã đóng balo.
        var inventory = InventoryManager.Instance;
        bool equipped = slot != null && inventory != null && inventory.GetCurrentEquippedSlot() == slot;
        float target = hovered ? 1 : equipped ? .8f : 0;
        if (Mathf.Abs(frame.highlight - target) < .001f)
            return;
        frame.highlight = Mathf.MoveTowards(frame.highlight, target, Time.unscaledDeltaTime * 7);
        frame.SetVerticesDirty();
    }

    private void OnDisable()
    {
        hovered = false;
        if (frame == null)
            return;
        frame.highlight = 0;
        frame.SetVerticesDirty();
    }
}
