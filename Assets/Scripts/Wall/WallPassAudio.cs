using System.Collections;
using UnityEngine;

// Phát âm thanh khi người chơi đi qua vùng trigger.
public class WallPassAudio : MonoBehaviour
{
    [Header("--- CẤU HÌNH ÂM THANH (AUDIO) ---")]
    public AudioSource audioSource;
    public AudioClip passSound;
    [Tooltip("Thời gian trễ (giây) trước khi phát âm thanh khi đi xuyên qua tường.")]
    public float audioStartDelay = 0f;
    [Tooltip("Mốc thời gian BẮT ĐẦU phát trong file audio (giây). Để 0 nếu muốn phát từ đầu.")]
    public float audioStartTime = 0f;
    [Tooltip("Mốc thời gian KẾT THÚC phát trong file audio (giây). Để 0 nếu muốn phát đến hết file.")]
    public float audioEndTime = 0f;
    [Header("--- CẤU HÌNH TÍNH NĂNG ---")]
    [Tooltip("Tích chọn nếu chỉ muốn phát âm thanh 1 lần duy nhất trong cả trận game.")]
    public bool playOnlyOnce = false;
    private bool hasTriggered = false;
    private Coroutine audioRoutine;
    private void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Kiểm tra xem đối tượng va chạm có phải là Player không
        if (other.CompareTag("Player"))
        {
            if (playOnlyOnce && hasTriggered)
                return;
            hasTriggered = true;
            PlayPassSound();
        }
    }

#region AUDIO CONTROL
    public void PlayPassSound()
    {
        if (audioRoutine != null)
            StopCoroutine(audioRoutine);
        audioRoutine = StartCoroutine(PlayAudioCustomRangeRoutine());
    }

    public void StopPassSound()
    {
        if (audioRoutine != null)
        {
            StopCoroutine(audioRoutine);
            audioRoutine = null;
        }

        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }

    private IEnumerator PlayAudioCustomRangeRoutine()
    {
        yield return GameSoundEffects.PlayRange(audioSource, passSound, audioStartDelay, audioStartTime, audioEndTime);
    }
#endregion
}
