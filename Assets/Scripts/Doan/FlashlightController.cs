using UnityEngine;

// Bật/tắt và căn hướng đèn pin theo camera.
public class FlashlightController : MonoBehaviour
{
    [Header("--- CẤU HÌNH ĐÈN PIN ---")]
    public Light flashlightLight; // Kéo Spot Light vào đây
    public KeyCode toggleKey = KeyCode.F; // Phím F để Bật/Tắt đèn pin
    private bool isOn = true;
    public Vector3 heldLocalPosition = new Vector3(0.01f, -0.06f, 0.13f);
    private Vector3 originalScale;
    private Quaternion lightLocalRotation;
    private bool heldInHand;
    private void Awake()
    {
        if (flashlightLight == null)
            flashlightLight = GetComponentInChildren<Light>(true);
        originalScale = transform.localScale;
        heldInHand = transform.parent != null && transform.parent.name == "RightHand";
        if (flashlightLight != null)
            lightLocalRotation = Quaternion.Inverse(transform.rotation) * flashlightLight.transform.rotation;
    }

    private void OnEnable()
    {
        isOn = true;
        if (heldInHand)
        {
            transform.localPosition = heldLocalPosition;
            transform.localRotation = Quaternion.identity;
            transform.localScale = originalScale * 0.55f;
        }

        if (flashlightLight != null)
            flashlightLight.enabled = true;
    }

    private void LateUpdate()
    {
        if (!heldInHand)
            return;
        Camera viewCamera = Camera.main;
        if (viewCamera != null)
            transform.rotation = viewCamera.transform.rotation * Quaternion.Inverse(lightLocalRotation);
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
            return;
        // Nhấn phím F để Bật / Tắt ánh sáng khi đang cầm đèn
        if (Input.GetKeyDown(toggleKey))
        {
            isOn = !isOn;
            if (flashlightLight != null)
            {
                flashlightLight.enabled = isOn;
            }
        }
    }
}
