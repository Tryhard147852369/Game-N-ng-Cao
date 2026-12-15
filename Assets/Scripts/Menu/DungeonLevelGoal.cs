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
    private bool portalOpened;
    private float gateOpenTimer;
    private Vector3 previousPlayerPosition;
    private Transform[] movingGatePieces;
    private Vector3[] gatePieceStartPositions;
    private int movingGatePieceCount;
    private GameObject portalVortex;
    private GameObject portalSurface;
    private GameObject exitSeal;
    private bool portalVisualsShown;
    private const float GateOpenDuration = 1.4f;
private void Start()
    {
        defeatPanel.SetActive(false);
        previousPlayerPosition = player.transform.position;
        if (exitPoint == null)
            return;

        Transform[] parts = exitPoint.GetComponentsInChildren<Transform>(true);
        movingGatePieces = new Transform[parts.Length];
        gatePieceStartPositions = new Vector3[parts.Length];
        foreach (Transform part in parts)
        {
            bool isBar = part.name == "Iron Gate Bar";
            bool isLowRail = part.name == "Iron Gate Rail" && part.localPosition.y < 3f;
            if (!isBar && !isLowRail)
                continue;
            movingGatePieces[movingGatePieceCount] = part;
            gatePieceStartPositions[movingGatePieceCount] = part.localPosition;
            movingGatePieceCount++;
        }

        Transform seal = exitPoint.Find("Blue Exit Seal");
        exitSeal = seal != null ? seal.gameObject : null;
        Transform surface = exitPoint.Find("Stone Portal Frame/Cylinder.001");
        portalSurface = surface != null ? surface.gameObject : null;
        Transform vortex = exitPoint.Find("Blue Vortex Portal");
        portalVortex = vortex != null ? vortex.gameObject : null;
        if (portalSurface != null)
            portalSurface.SetActive(false);
        if (portalVortex != null)
            portalVortex.SetActive(false);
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
        if (portalOpened)
        {
            gateOpenTimer = Mathf.Min(gateOpenTimer + Time.deltaTime, GateOpenDuration);
            float lift = Mathf.SmoothStep(0f, 7.4f, gateOpenTimer / GateOpenDuration);
            for (int i = 0; i < movingGatePieceCount; i++)
                if (movingGatePieces[i] != null)
                    movingGatePieces[i].localPosition = gatePieceStartPositions[i] + Vector3.up * lift;

            if (gateOpenTimer >= GateOpenDuration && !portalVisualsShown)
                ShowPortal();

            if (gateOpenTimer >= GateOpenDuration && CrossedPortal())
            {
                EnterNextLevel();
                return;
            }
        }
        previousPlayerPosition = player.transform.position;
    }

private void UpdateObjective()
    {
        bool hasKey = inventory.slots.Exists(s => s != null && s.item == key && s.count > 0);
        bool cleared = guardian == null || guardian.currentHealth <= 0;
        bool near = NearExit();
        string task = !hasKey ? "Tìm chìa khóa tại kho phía Tây Bắc." : !cleared ? "Hạ lính gác ở cửa phía Đông Bắc." : "Đến cổng sáng xanh để sang màn 2.";
        if (portalOpened)
            task = "Bước qua cổng xoáy để sang màn 2.";
        else if (near && hasKey && cleared)
            task = "Chuột phải mở cổng · Bước qua để sang màn 2";

        string message = "KHU NGỤC BỎ HOANG\n" + task;
        if (objective.text != message)
            objective.text = message;
        if (near && hasKey && cleared && !portalOpened && Input.GetMouseButtonDown(1))
            OpenPortal();
    }

private bool NearExit()
    {
        if (exitPoint == null)
            return false;
        Vector3 target = exitPoint.position - exitPoint.forward * 0.8f + Vector3.up * 2.5f;
        Vector3 eye = player.transform.position + Vector3.up * 1.2f;
        return Vector3.Distance(eye, target) < 6f && !Physics.Linecast(eye, target, ~0, QueryTriggerInteraction.Ignore);
    }

private void OpenPortal()
    {
        portalOpened = true;
        gateOpenTimer = 0f;
        if (exitSeal != null)
            exitSeal.SetActive(false);
    }

private void ShowPortal()
    {
        portalVisualsShown = true;
        if (portalVortex == null)
            return;

        portalVortex.SetActive(true);
        ParticleSystem[] effects = portalVortex.GetComponentsInChildren<ParticleSystem>(true);
        foreach (ParticleSystem effect in effects)
            effect.Play(true);
    }


    private bool CrossedPortal()
    {
        Vector3 plane = exitPoint.position + exitPoint.forward * 0.65f;
        Vector3 before = previousPlayerPosition - plane;
        Vector3 now = player.transform.position - plane;
        float previousSide = Vector3.Dot(before, exitPoint.forward);
        float currentSide = Vector3.Dot(now, exitPoint.forward);
        float across = Mathf.Abs(Vector3.Dot(now, exitPoint.right));
        float height = player.transform.position.y - exitPoint.position.y;
        return previousSide < 0f && currentSide >= 0f && across < 2.4f && height > 0.3f && height < 6.5f;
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
        ended = true;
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
