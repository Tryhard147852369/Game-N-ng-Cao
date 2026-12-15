using UnityEngine;
using TMPro;

// Hiện gợi ý nhặt đồ và thông báo ngắn trên HUD.
public class ItemNotification : MonoBehaviour
{
    public static ItemNotification Instance;
    public TMP_FontAsset pickupHintFont;
    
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

        if (pickupHintFont != null)
            notificationText.font = pickupHintFont;
        notificationText.fontStyle = FontStyles.Bold;
        notificationText.color = new Color(0.776f, 0.149f, 0.133f, 1f);
        notificationText.textWrappingMode = TextWrappingModes.NoWrap;
        notificationText.alignment = TextAlignmentOptions.Center;
        notificationText.enableAutoSizing = true;
        notificationText.fontSizeMin = 13f;
        notificationText.fontSizeMax = 18f;
        if (notificationText.rectTransform.sizeDelta.x < 620f)
            notificationText.rectTransform.sizeDelta = new Vector2(620f, 54f);

        string upperMessage = message.ToUpperInvariant();
        if (notificationText.text != upperMessage)
            notificationText.text = upperMessage;
        hideTimer = 0f;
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
