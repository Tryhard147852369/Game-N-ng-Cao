using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    [SerializeField] private float eyeHeight = 1.65f;
    [SerializeField] private float fieldOfView = 72f;

    

    private float pitch;
    private float yaw;
    private Vector3 firstPersonPosition;
    private Transform cameraPivot;
    private Transform playerCamera;
    
    private Camera viewCameraComponent;
    
    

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
    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;
    ApplyView();
}

private void Update()
{
    if (Cursor.lockState != CursorLockMode.Locked || Time.timeScale == 0f) return;

    yaw += Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
    pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime, -80f, 80f);
    transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

    if (cameraPivot != null)
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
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
