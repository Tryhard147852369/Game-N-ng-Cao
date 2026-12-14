using UnityEngine;
using UnityEngine.SceneManagement;

// Tạm dừng rồi khôi phục đúng các điều khiển đang dùng.
public sealed class DungeonPauseMenu : MonoBehaviour
{
    public GameObject panel;
    public Behaviour[] playerControls;
    private bool paused;
    private bool[] previousStates;
    private CursorLockMode previousLock;
    private bool previousCursor;
    private PlayerHealth player;
    private bool hasLevelGoal;
    private bool ended;
    private void Start()
    {
        Time.timeScale = 1;
        panel.SetActive(false);
        AudioListener.volume = PlayerPrefs.GetFloat("Volume", .8f);
        player = FindAnyObjectByType<PlayerHealth>();
        hasLevelGoal = FindAnyObjectByType<DungeonLevelGoal>() != null;
    }

    private void Update()
    {
        // Màn 1 đã có bảng thua riêng; Màn 2 dùng lại khung pause.
        if (!ended && !hasLevelGoal && player != null && player.currentHealth <= 0f)
            ShowResult(false);
        if (ended || (Time.timeScale == 0f && !paused)) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (paused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        if (paused)
            return;
        previousLock = Cursor.lockState;
        previousCursor = Cursor.visible;
        previousStates = new bool[playerControls.Length];
        for (int i = 0; i < playerControls.Length; i++)
        {
            if (playerControls[i] == null)
                continue;
            previousStates[i] = playerControls[i].enabled;
            playerControls[i].enabled = false;
        }

        paused = true;
        panel.SetActive(true);
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Trả lại trạng thái chuột cũ, kể cả khi đang mở Balo.
    public void Resume()
    {
        if (ended) { Retry(); return; }
        if (!paused)
            return;
        for (int i = 0; i < playerControls.Length; i++)
            if (playerControls[i] != null)
                playerControls[i].enabled = previousStates[i];
        paused = false;
        panel.SetActive(false);
        Time.timeScale = 1;
        Cursor.lockState = previousLock;
        Cursor.visible = previousCursor;
    }

    public void ShowResult(bool victory)
    {
        if (ended) return;
        Pause();
        ended = true;
        // Giữ các nút và khung đã thiết kế, chỉ thay nội dung kết quả.
        foreach (var label in panel.GetComponentsInChildren<TMPro.TMP_Text>(true))
        {
            if (label.text == "TẠM DỪNG") label.text = victory ? "BẠN ĐÃ CHIẾN THẮNG" : "BẠN ĐÃ GỤC NGÃ";
            else if (label.text == "TIẾP TỤC") label.text = "CHƠI LẠI";
            else if (label.text.StartsWith("Nghỉ một chút"))
                label.text = victory ? "Đã thoát khỏi hầm ngục." : "Chuẩn bị trang bị rồi thử lại nhé.";
            else if (label.text.StartsWith("ESC")) label.text = "Chơi lại hoặc trở về menu chính.";
        }
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }

    private void OnDestroy()
    {
        Time.timeScale = 1;
    }
}
