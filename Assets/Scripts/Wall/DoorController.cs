using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Kiểm tra chìa trên tay, xoay chìa rồi mở cánh cửa.
public class DoorController : MonoBehaviour
{
    public GameObject keyInHand;
    public float interactDistance = 5.5f;
    public bool destroyKeyAfterUse = true;
    public float openAngle = 100f;
    public float openDuration = 1.1f;
    public float keyTurnAngle = 155f;
    public float keyTurnDuration = 0.75f;
    public float keyPushDistance = 0.12f;
    public AudioClip openSound;
    private Quaternion closedRotation;
    private Transform hinge;
    private bool isOpening;
    private bool isOpen;
    public bool IsOpen => isOpen;
    private float leafDirection = 1f;
    private void Awake()
    {
        hinge = transform;
        PrepareHinge();
        closedRotation = hinge.localRotation;
        if (openSound == null)
            openSound = Resources.Load<AudioClip>("SFX/DoorOpen");
    }

    public void TryOpenDoor()
    {
        if (Time.timeScale == 0f || Cursor.lockState != CursorLockMode.Locked || MouseMovement.CursorCapturedThisFrame)
            return;
        if (isOpen || isOpening || !IsRequiredKeyEquipped())
            return;
        if (FindTarget(Camera.main, interactDistance) == this)
            StartCoroutine(OpenDoor());
    }

    // Vùng ngắm rộng hơn, không phải trúng đúng ổ khóa.
    public static DoorController FindTarget(Camera camera, float distance = 5.5f)
    {
        if (camera == null) return null;
        Ray ray = camera.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        DoorController target = null;
        float best = float.PositiveInfinity;
        foreach (Collider collider in Physics.OverlapSphere(ray.origin, distance, ~0, QueryTriggerInteraction.Ignore))
        {
            DoorController door = collider.GetComponentInParent<DoorController>();
            if (door == null || door.isOpen) continue;
            Vector3 point = AimPoint(collider.bounds, ray);
            Vector3 offset = point - ray.origin;
            float ahead = Vector3.Dot(offset, ray.direction);
            float miss = Vector3.Cross(offset, ray.direction).magnitude;
            if (ahead < 0.1f || offset.magnitude > distance || miss > 1.35f) continue;
            float score = miss + offset.magnitude * 0.08f;
            if (score >= best || !door.HasClearView(camera, point)) continue;
            best = score;
            target = door;
        }
        return target;
    }

    private static Vector3 AimPoint(Bounds bounds, Ray ray)
    {
        float along = Mathf.Max(0f, Vector3.Dot(bounds.center - ray.origin, ray.direction));
        return bounds.ClosestPoint(ray.GetPoint(along));
    }

    // Bỏ qua cơ thể và vật đang cầm; tường vẫn chắn tương tác.
    private bool HasClearView(Camera camera, Vector3 point)
    {
        Vector3 direction = point - camera.transform.position;
        foreach (RaycastHit hit in Physics.RaycastAll(camera.transform.position, direction.normalized, direction.magnitude, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform.IsChildOf(camera.transform.root)) continue;
            if (hit.collider.GetComponentInParent<ItemPickup>() != null) continue;
            if (hit.collider.GetComponentInParent<DoorController>() == this) continue;
            return false;
        }
        return true;
    }

    public string InteractionHint()
    {
        if (isOpening) return "ĐANG MỞ CỬA...";
        if (IsRequiredKeyEquipped()) return "[CHUỘT PHẢI] MỞ CỬA";
        string key = keyInHand != null && keyInHand.name.Contains("02") ? "CHÌA II" : "CHÌA I";
        return "CẦM " + key + " Ở Ô NHANH [1–3] ĐỂ MỞ CỬA";
    }

    private bool IsRequiredKeyEquipped()
    {
        if (keyInHand == null || !keyInHand.activeInHierarchy || InventoryManager.Instance == null)
            return false;

        InventorySlotUI slot = InventoryManager.Instance.GetCurrentEquippedSlot();
        if (slot == null || slot.item == null)
            return false;

        WeaponData keyData = keyInHand.GetComponent<WeaponData>();
        string requiredKey = keyData != null ? keyData.weaponName : keyInHand.name;
        return string.Equals(NormalizeKeyName(slot.item.itemName), NormalizeKeyName(requiredKey), System.StringComparison.OrdinalIgnoreCase);
    }

    private string NormalizeKeyName(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        return value.Replace("_Data", "").Replace("_Item", "").Replace("_", "").Replace("-", "").Trim();
    }


    private IEnumerator OpenDoor()
    {
        isOpening = true;
        PlayerCharacterAnimation characterAnimation = keyInHand.GetComponentInParent<PlayerCharacterAnimation>();
        if (characterAnimation != null)
            characterAnimation.PlayUnlock();
        yield return AnimateKey();
        ConsumeKey();
        yield return RotateDoor();
        NavMeshObstacle obstacle = GetComponent<NavMeshObstacle>();
        if (obstacle != null)
            obstacle.enabled = false;
        isOpen = true;
        isOpening = false;
    }

    private IEnumerator AnimateKey()
    {
        Transform key = keyInHand.transform;
        Vector3 keyPosition = key.localPosition;
        Quaternion keyRotation = key.localRotation;
        Vector3 insertedPosition = keyPosition + new Vector3(-0.1f, 0.16f, Mathf.Max(keyPushDistance, 0.22f));
        Quaternion turnedRotation = keyRotation * Quaternion.AngleAxis(Mathf.Max(keyTurnAngle, 110f), Vector3.right);
        float turnDuration = Mathf.Max(keyTurnDuration, 1.1f);
        yield return TurnKey(key, keyPosition, keyRotation, insertedPosition, turnedRotation, turnDuration * 0.55f);
        yield return new WaitForSeconds(0.15f);
        yield return TurnKey(key, insertedPosition, turnedRotation, keyPosition, keyRotation, turnDuration * 0.45f);
    }

    private void ConsumeKey()
    {
        if (destroyKeyAfterUse)
        {
            InventoryManager inventory = InventoryManager.Instance;
            if (inventory == null)
                inventory = FindAnyObjectByType<InventoryManager>();
            if (inventory != null)
                inventory.RemoveExactWeaponFromInventory(keyInHand.name);
            else
                keyInHand.SetActive(false);
        }
    }

    private IEnumerator RotateDoor()
    {
        PlayBossMusicAfterSecondDoor();
        if (openSound != null)
            AudioSource.PlayClipAtPoint(openSound, transform.position, 0.8f);
        Camera camera = Camera.main;
        float side = camera != null && Vector3.Dot(camera.transform.position - transform.position, transform.forward) < 0f ? -1f : 1f;
        Quaternion openRotation = closedRotation * Quaternion.Euler(0f, openAngle * side * leafDirection, 0f);
        float elapsed = 0f;
        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / openDuration);
            t = t * t * (3f - 2f * t);
            hinge.localRotation = Quaternion.Slerp(closedRotation, openRotation, t);
            yield return null;
        }

        hinge.localRotation = openRotation;
    }

    private void PlayBossMusicAfterSecondDoor()
    {
        if (!gameObject.name.Trim().Equals("Door_Middle", System.StringComparison.OrdinalIgnoreCase)) return;

        AudioClip music = Resources.Load<AudioClip>("SFX/Man2Door2Music");
        if (music == null) return;

        AudioSource source = GetComponent<AudioSource>();
        if (source == null) source = gameObject.AddComponent<AudioSource>();
        source.clip = music;
        source.loop = true;
        source.volume = 0.2f;
        source.spatialBlend = 0f;
        source.playOnAwake = false;
        source.Play();
    }

    private IEnumerator TurnKey(Transform key, Vector3 startPosition, Quaternion startRotation, Vector3 endPosition, Quaternion endRotation, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            t = t * t * (3f - 2f * t);
            key.localPosition = Vector3.Lerp(startPosition, endPosition, t);
            key.localRotation = Quaternion.Slerp(startRotation, endRotation, t);
            yield return null;
        }

        key.localPosition = endPosition;
        key.localRotation = endRotation;
    }

    private void PrepareHinge()
    {
        MeshFilter mesh = GetComponent<MeshFilter>();
        if (mesh == null || mesh.sharedMesh == null)
            return;
        Bounds bounds = mesh.sharedMesh.bounds;
        bool originAtEdge = Mathf.Min(Mathf.Abs(bounds.min.x), Mathf.Abs(bounds.max.x)) < bounds.size.x * 0.12f;
        if (originAtEdge)
        {
            leafDirection = Mathf.Abs(bounds.min.x) < Mathf.Abs(bounds.max.x) ? 1f : -1f;
            return;
        }

        Transform oldParent = transform.parent;
        Vector3 hingePosition = transform.TransformPoint(new Vector3(bounds.min.x, 0f, 0f));
        Quaternion hingeRotation = transform.rotation;
        hinge = new GameObject(name + " Hinge").transform;
        hinge.SetParent(oldParent, true);
        hinge.SetPositionAndRotation(hingePosition, hingeRotation);
        transform.SetParent(hinge, true);
    }
}
