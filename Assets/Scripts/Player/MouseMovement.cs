using UnityEngine;
using UnityEngine.EventSystems;

// Điều khiển camera góc nhìn thứ nhất và khóa chuột.
public class MouseMovement : MonoBehaviour
{
    private static int cursorCapturedFrame = -1;
    public static bool CursorCapturedThisFrame => cursorCapturedFrame == Time.frameCount;

    public float mouseSensitivity = 100f;
    [SerializeField]
    private float eyeHeight = 1.65f;
    [SerializeField]
    private float fieldOfView = 72f;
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
        if (Time.timeScale == 0f)
        {
            wasPaused = true;
            return;
        }

        if (wasPaused)
        {
            wasPaused = false;
            if (CanLockCursor())
                LockCursor();
        }

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            // Reacquire the cursor; LockCursor marks this frame so combat ignores the click.
            if (Input.GetMouseButtonDown(0) && CanLockCursor() && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
            {
                LockCursor();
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
        if (hasFocus && CanLockCursor())
            LockCursor();
    }

    private bool CanLockCursor()
    {
        if (Time.timeScale == 0f)
            return false;
        if (toggleUI != null && toggleUI.inventoryPanel != null && toggleUI.inventoryPanel.activeInHierarchy)
            return false;
        if (bossHealth == null)
            bossHealth = FindAnyObjectByType<NewEnemyHealth>();
        if (bossHealth != null && bossHealth.IsDead && bossHealth.victoryCanvasGroup != null && bossHealth.victoryCanvasGroup.gameObject.activeInHierarchy)
            return false;
        return true;
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        cursorCapturedFrame = Time.frameCount;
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
        if (character != null)
            character.SetFirstPerson(playerCamera);
    }
}
