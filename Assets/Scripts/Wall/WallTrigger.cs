using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Hiện bảng chiến thắng khi chạm vùng thoát cuối màn.
public class WallTrigger : MonoBehaviour
{
    [Header("UI Component References")]
    public GameObject victoryPanel;
    public NewEnemyHealth boss;
    public TextMeshProUGUI messageText;
    [Header("--- ẨN CÁC UI KHÁC KHI THẮNG (Tùy chọn) ---")]
    [Tooltip("Kéo các UI/HUD cần ẩn khi hiện bảng Victory vào đây (ví dụ: Thanh máu, Tâm ngắm, Kho đồ...)")]
    public GameObject[] elementsToHide;
    [Header("Cấu hình Màu sắc")]
    public Color backgroundColor = new Color(0f, 0f, 0f, 0.85f); // Nền đen mờ
    public Color textColor = new Color(1f, 0.84f, 0f, 1f); // Chữ vàng kim
    [Header("Cấu hình Thông báo")]
    [TextArea(2, 5)]
    public string customMessage = "Bạn đã chiến thắng!! GG";
    public float autoHideDelay = 0f; // Để 0 nếu muốn bảng victory hiện vĩnh viễn
    [Header("--- CẤU HÌNH DỪNG GAME & ÂM THANH ---")]
    [Tooltip("Kéo đối tượng Basement_Wall_Var1 (chứa script WallPassAudio) vào đây")]
    public WallPassAudio basementWallAudio;
    [Tooltip("Thời gian (giây) âm thanh tiếp tục phát từ thời điểm chạm tường trước khi dừng hẳn.")]
    public float audioDuration = 5f;
    private Coroutine hideCoroutine;
    private Coroutine audioStopCoroutine;
    private bool isReadyToTrigger = false;
    private void Awake()
    {
        // Ẩn bảng thông báo ngay từ lúc khởi tạo Scene
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }

    private IEnumerator Start()
    {
        Time.timeScale = 1f;
        // Đợi 0.5 giây sau khi load game xong mới bật nhận va chạm
        yield return new WaitForSeconds(0.5f);
        isReadyToTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Nếu chưa hết 0.5s đầu game -> Bỏ qua va chạm
        if (!isReadyToTrigger)
            return;
        if (other.CompareTag("Player"))
        {
            ShowMessage();
        }
    }

    public void ShowMessage()
    {
        // Chỉ tính chiến thắng sau khi Chúa Ngục đã bị hạ.
        if (boss != null && !boss.IsDead) return;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (elementsToHide != null)
            foreach (var element in elementsToHide)
                if (element != null)
                    element.SetActive(false);
        PlayVictoryAudio();
        DungeonPauseMenu pause = FindAnyObjectByType<DungeonPauseMenu>();
        if (pause != null)
        {
            if (victoryPanel != null) victoryPanel.SetActive(false);
            pause.ShowResult(true);
            return;
        }
        ShowVictoryPanel();
        if (autoHideDelay <= 0f)
            return;
        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);
        hideCoroutine = StartCoroutine(HideMessageRoutine());
    }

    private void PlayVictoryAudio()
    {
        if (basementWallAudio == null)
            return;
        if (basementWallAudio.audioSource != null && !basementWallAudio.audioSource.isPlaying)
            basementWallAudio.PlayPassSound();
        if (audioStopCoroutine != null)
            StopCoroutine(audioStopCoroutine);
        audioStopCoroutine = StartCoroutine(StopAudioAfterDelayRoutine(audioDuration));
    }

    private void ShowVictoryPanel()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            if (victoryPanel.TryGetComponent(out Image image))
                image.color = backgroundColor;
            if (victoryPanel.TryGetComponent(out CanvasGroup group))
            {
                group.alpha = 1f;
                group.interactable = true;
                group.blocksRaycasts = true;
            }
        }

        if (messageText == null)
            return;
        messageText.gameObject.SetActive(true);
        messageText.text = customMessage;
        messageText.color = textColor;
    }

    private IEnumerator StopAudioAfterDelayRoutine(float delay)
    {
        // WaitForSecondsRealtime đếm giây chính xác kể cả khi Time.timeScale = 0
        yield return new WaitForSecondsRealtime(delay);
        if (basementWallAudio != null)
        {
            basementWallAudio.StopPassSound();
        }
    }

    private IEnumerator HideMessageRoutine()
    {
        yield return new WaitForSecondsRealtime(autoHideDelay);
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }
}
