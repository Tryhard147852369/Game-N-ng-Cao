using UnityEngine;
using UnityEngine.EventSystems;

public class MouseMovement : MonoBehaviour
{
    public static bool CursorCapturedThisFrame { get; private set; }

    public float mouseSensitivity = 100f;
    [SerializeField] private float eyeHeight = 1.65f;
    [SerializeField] private float fieldOfView = 72f;

    

    private float pitch;
    private float yaw;
    private Vector3 firstPersonPosition;
    private Transform cameraPivot;
    private Transform playerCamera;
    
    private Camera viewCameraComponent;

    private ToggleUI toggleUI;
    private NewEnemyHealth bossHealth;
    private bool wasPaused;

private void Start()
{
    var camera = GetComponentInChildren<Camera>();
    if (camera == null)
    {
        Debug.LogError("Player is missing a child Camera.", this);
        enabled = false;
        return;
    }

    viewCameraComponent = camera;
    toggleUI = GetComponent<ToggleUI>();
    bossHealth = FindAnyObjectByType<NewEnemyHealth>();
    playerCamera = camera.transform;
    firstPersonPosition = transform.InverseTransformPoint(playerCamera.position);
    firstPersonPosition.y = eyeHeight;
    firstPersonPosition.z = 0.08f;

    cameraPivot = new GameObject("Camera Pivot").transform;
    cameraPivot.SetParent(transform, false);
    playerCamera.SetParent(cameraPivot, false);
    playerCamera.localPosition = Vector3.zero;

    yaw = transform.localEulerAngles.y;
    mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", mouseSensitivity);
    LockCursor();
    ApplyView();
}

private void Update()
{
    CursorCapturedThisFrame = false;

    if (Time.timeScale == 0f)
    {
        wasPaused = true;
        return;
    }

    if (wasPaused)
    {
        wasPaused = false;
        if (CanLockCursor()) LockCursor();
    }

    if (Cursor.lockState != CursorLockMode.Locked)
    {
        // Click gameplay to recapture the cursor if Windows or Unity released it.
        if (Input.GetMouseButtonDown(0) && CanLockCursor()
            && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
        {
            LockCursor();
            CursorCapturedThisFrame = true;
        }
        return;
    }

    yaw += Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
    pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime, -80f, 80f);
    transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

    if (cameraPivot != null)
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
}

private void OnApplicationFocus(bool hasFocus)
{
    if (hasFocus && CanLockCursor()) LockCursor();
}

private bool CanLockCursor()
{
    if (Time.timeScale == 0f) return false;
    if (toggleUI != null && toggleUI.inventoryPanel != null && toggleUI.inventoryPanel.activeInHierarchy) return false;
    if (bossHealth == null) bossHealth = FindAnyObjectByType<NewEnemyHealth>();
    if (bossHealth != null && bossHealth.IsDead) return false;
    return true;
}

private void LockCursor()
{
    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;
}

private void ApplyView()
{
    if (cameraPivot != null)
    {
        cameraPivot.localPosition = firstPersonPosition;
        playerCamera.localPosition = Vector3.zero;
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    if (viewCameraComponent != null)
        viewCameraComponent.fieldOfView = fieldOfView;

    var character = GetComponent<PlayerCharacterAnimation>();
    if (character != null) character.SetFirstPerson(playerCamera);
}
}
