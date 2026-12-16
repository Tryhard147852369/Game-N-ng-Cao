using TMPro;
using UnityEngine;

// Nhắc việc cần làm theo chìa và cửa hiện tại của màn 2.
public sealed class DungeonKeyGuide : MonoBehaviour
{
    public ItemPickup firstKey, bossKey;
    public DoorController firstDoor, bossDoor;
    public NewEnemyHealth boss;
    public TMP_Text objective;
    public GameObject guardTrail, hallTrail;
    private string lastTask;

    private void Update()
    {
        if (objective == null || firstDoor == null || bossDoor == null)
            return;
        string task = CurrentTask();
        if (task == lastTask)
            return;
        lastTask = task;
        UpdateTrails();
        objective.text = "MÀN 2 – HẦM NGỤC\n" + task;
    }

    // Mỗi chặng chỉ hiện dấu vết tới mục tiêu đang cần tìm.
    private void UpdateTrails()
    {
        bool findKey = firstDoor.IsOpen && bossKey != null;
        if (guardTrail != null) guardTrail.SetActive(findKey);
        // Giữ dấu tới cổng sau khi mở để người chơi còn biết lối vào.
        if (hallTrail != null) hallTrail.SetActive(bossKey == null && (boss == null || !boss.IsDead));
    }

    // Chỉ đổi chữ khi người chơi hoàn thành một bước.
    private string CurrentTask()
    {
        if (boss != null && boss.IsDead)
            return "Qua cửa cuối đại sảnh để tìm lối thoát.";
        if (bossDoor.IsOpen)
            return "Tiêu diệt Chúa Ngục trong đại sảnh.";
        if (!firstDoor.IsOpen)
            return firstKey != null ? "Nhặt chìa I trên bệ đèn vàng ở khu giam."
                : "Trang bị chìa I (1–3), ngắm cửa và chuột phải.";
        return bossKey != null ? "Theo dấu chân bụi tới chìa II ở khu canh gác."
            : "Theo dấu chân tới đại sảnh, cầm chìa II và chuột phải.";
    }
}
