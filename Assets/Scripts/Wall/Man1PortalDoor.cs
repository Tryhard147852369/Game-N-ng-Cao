using UnityEngine;

// Điểm gọi mở cổng từ Inspector; nhiệm vụ và chuyển màn do DungeonLevelGoal quản lý.
public class Man1PortalDoor : MonoBehaviour
{
    private DungeonLevelGoal goal;
    public void TryOpen()
    {
        if (goal == null)
            goal = FindAnyObjectByType<DungeonLevelGoal>();
        if (goal != null)
            goal.TryOpenPortal();
    }
}
