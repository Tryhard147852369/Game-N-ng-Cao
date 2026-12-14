using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Điều kiện qua Màn 2 và bảng thua ở Màn 1.
public sealed class DungeonLevelGoal : MonoBehaviour
{
    public PlayerHealth player;
    public InventoryManager inventory;
    public ItemData key;
    public EnemyHealth guardian;
    public Transform exitPoint;
    public TMP_Text objective;
    public GameObject defeatPanel;
    public DungeonPauseMenu pauseMenu;
    private bool ended;
    private void Start()
    {
        defeatPanel.SetActive(false);
    }

    private void Update()
    {
        if (ended)
            return;
        if (player.currentHealth <= 0)
        {
            Defeat();
            return;
        }

        if (Time.timeScale == 0)
            return;
        UpdateObjective();
    }

    private void UpdateObjective()
    {
        bool hasKey = inventory.slots.Exists(s => s != null && s.item == key && s.count > 0);
        bool cleared = guardian == null || guardian.currentHealth <= 0;
        string task = !hasKey ? "Tìm chìa khóa tại kho phía Tây Bắc." : !cleared ? "Hạ lính gác ở cửa phía Đông Bắc." : "Đến cổng sáng xanh để sang màn 2.";
        bool near = NearExit();
        if (near && hasKey && cleared)
            task = "Nhấn [E] mở cổng · Sang màn 2";
        string message = "KHU NGỤC BỎ HOANG\n" + task;
        if (objective.text != message)
            objective.text = message;
        if (near && hasKey && cleared && Input.GetKeyDown(KeyCode.E))
            EnterNextLevel();
    }

    private bool NearExit()
    {
        // Không mở cổng từ phía bên kia tường.
        Vector3 target = exitPoint.position + Vector3.up * 2;
        return Vector3.Distance(player.transform.position, target) < 6f && !Physics.Linecast(player.transform.position, target, ~0, QueryTriggerInteraction.Ignore);
    }

    private void Defeat()
    {
        // Canvas vẫn hoạt động sau khi Player bị tắt.
        ended = true;
        pauseMenu.enabled = false;
        pauseMenu.panel.SetActive(false);
        defeatPanel.SetActive(true);
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void EnterNextLevel()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Man2");
    }

    public void Retry()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Man1");
    }

    public void MainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
}
