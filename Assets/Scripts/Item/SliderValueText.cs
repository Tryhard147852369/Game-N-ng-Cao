using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Hiển thị số hiện tại và tối đa của thanh máu/thể lực.
public sealed class SliderValueText : MonoBehaviour
{
    public Slider slider;
    public TMP_Text label;
    private int lastValue = -1, lastMax = -1;
    private void OnEnable()
    {
        Refresh();
    }

    private void LateUpdate()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (slider == null || label == null)
            return;
        int value = Mathf.CeilToInt(slider.value);
        int maximum = Mathf.CeilToInt(slider.maxValue);
        if (value == lastValue && maximum == lastMax)
            return;
        // Chỉ đổi chữ khi số máu hoặc thể lực thay đổi.
        label.SetText("{0} / {1}", value, maximum);
        lastValue = value;
        lastMax = maximum;
    }
}
