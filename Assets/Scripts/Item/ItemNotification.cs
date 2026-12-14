using UnityEngine;
using TMPro;

// Hiện gợi ý nhặt đồ và thông báo ngắn trên HUD.
public class ItemNotification : MonoBehaviour
{
    public static ItemNotification Instance;
    public TMP_Text notificationText;
    private float hideTimer;
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Ẩn toàn bộ chữ ngay khi vừa load Scene
        if (notificationText != null)
        {
            notificationText.text = "";
        }
    }

    void Update()
    {
        if (hideTimer > 0)
        {
            hideTimer -= Time.deltaTime;
            if (hideTimer <= 0)
            {
                notificationText.text = "";
            }
        }
    }

    public void ShowNotification(string message, float timeDuration = 2f)
    {
        if (notificationText == null)
            return;
        notificationText.text = message;
        hideTimer = timeDuration;
    }

    public void ShowHint(string message)
    {
        if (notificationText == null)
            return;
        if (notificationText.text != message)
            notificationText.text = message;
        hideTimer = 0f; // Giữ gợi ý đến khi không còn nhìn vào vật phẩm.
    }

    public void ClearHint()
    {
        if (notificationText == null)
            return;
        if (hideTimer <= 0)
        {
            notificationText.text = "";
        }
    }
}
