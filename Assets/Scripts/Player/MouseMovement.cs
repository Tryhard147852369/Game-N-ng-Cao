using UnityEngine;

public class MouseMovement : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    private const float thirdPersonLookDown = 4f;

    private float pitch;
    private float yaw;
    private Vector3 firstPersonPosition;
    private Transform cameraPivot;
    private Transform playerCamera;
    private bool thirdPerson;
    private Camera viewCameraComponent;
    private float thirdPersonFov;
    private const float firstPersonFov = 72f;

private void Start()
{
    var camera = GetComponentInChildren<Camera>();
    if (camera != null)
    {
        viewCameraComponent = camera;
        thirdPersonFov = camera.fieldOfView;
        playerCamera = camera.transform;
        firstPersonPosition = transform.InverseTransformPoint(playerCamera.position);
        firstPersonPosition.y = 1.65f;
        firstPersonPosition.z = 0.08f;
        cameraPivot = new GameObject("Camera Pivot").transform;
        cameraPivot.SetParent(transform, false);
        playerCamera.SetParent(cameraPivot, false);
        playerCamera.localPosition = Vector3.zero;
    }

    yaw = transform.localEulerAngles.y;
    mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", mouseSensitivity);
    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;
    ApplyView();
}

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.V) && Cursor.lockState == CursorLockMode.Locked && Time.timeScale > 0f)
        {
            thirdPerson = !thirdPerson;
            ApplyView();
        }

        if (Cursor.lockState != CursorLockMode.Locked || Time.timeScale == 0f) return;

        yaw += Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime, -80f, 80f);
        transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

        if (cameraPivot != null)
            cameraPivot.localRotation = Quaternion.Euler(pitch + (thirdPerson ? thirdPersonLookDown : 0f), 0f, 0f);
    }

private void ApplyView()
{
    if (cameraPivot != null)
    {
        cameraPivot.localPosition = thirdPerson ? new Vector3(0.75f, 1.8f, 0f) : firstPersonPosition;
        playerCamera.localPosition = thirdPerson ? new Vector3(0f, 0f, -4.5f) : Vector3.zero;
        cameraPivot.localRotation = Quaternion.Euler(pitch + (thirdPerson ? thirdPersonLookDown : 0f), 0f, 0f);
    }

    if (viewCameraComponent != null)
        viewCameraComponent.fieldOfView = thirdPerson ? thirdPersonFov : firstPersonFov;

    var character = GetComponent<PlayerCharacterAnimation>();
    if (character != null) character.SetView(thirdPerson, playerCamera);
}
}
