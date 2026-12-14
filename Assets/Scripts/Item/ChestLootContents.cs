using UnityEngine;

// Chọn ngẫu nhiên đồ hồi máu, vũ khí và nước trong rương.
public class ChestLootContents : MonoBehaviour
{
    [Header("Mỗi rương có một món cho từng nhóm")]
    public GameObject[] healthOptions;
    public GameObject[] weaponOptions;
    public GameObject[] waterOptions;
    private void Awake()
    {
        PickOne(healthOptions);
        PickOne(weaponOptions);
        PickOne(waterOptions);
    }

    // Mỗi nhóm chỉ bật một lựa chọn ngẫu nhiên.
    private void PickOne(GameObject[] options)
    {
        if (options == null || options.Length == 0)
            return;
        int chosenIndex = Random.Range(0, options.Length);
        for (int i = 0; i < options.Length; i++)
        {
            if (options[i] != null)
                options[i].SetActive(i == chosenIndex);
        }
    }
}
