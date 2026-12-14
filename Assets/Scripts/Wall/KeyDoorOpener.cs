using UnityEngine;

// Cho phép dùng chuột phải để mở cửa bằng chìa đang cầm.
public class KeyDoorOpener : MonoBehaviour
{
    [Header("Mã định danh chìa khóa này")]
    public string keyID = "Key_01";
    [Header("Khoảng cách mở cửa tối đa")]
    public float interactDistance = 5f;
    private void Update()
    {
        // Cho phép dùng chìa khóa bằng chuột phải.
        if (Input.GetMouseButtonDown(1))
        {
            TryUnlockDoor();
        }
    }

    private void TryUnlockDoor()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null)
            return;
        // Tìm cánh cửa đầu tiên dưới tâm ngắm.
        Ray ray = mainCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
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
