using UnityEngine;

// Nạp và dùng lại các âm thanh gameplay.
public static class GameSoundEffects
{
    private static AudioClip pickupClip;
    private static AudioClip swingClip;
    private static AudioClip healingClip;
    private static AudioClip monsterHitClip;
    public static void PlayPickup(Vector3 position)
    {
        Play(ref pickupClip, "SFX/ItemPickupUser", position, 0.75f);
    }

    public static void PlaySwing(Vector3 position)
    {
        Play(ref swingClip, "SFX/WeaponSwing", position, 0.45f);
    }

    public static void PlayHealing(Vector3 position)
    {
        Play(ref healingClip, "SFX/Healing", position, 0.65f);
    }

    public static void PlayMonsterHit(Vector3 position)
    {
        Play(ref monsterHitClip, "SFX/MonsterHitCustom", position, 0.8f);
    }

    private static void Play(ref AudioClip clip, string resourcePath, Vector3 position, float volume)
    {
        if (clip == null)
            clip = Resources.Load<AudioClip>(resourcePath);
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, position, volume);
    }

    // Mốc kết thúc bằng 0 nghĩa là phát đến hết clip.
    public static System.Collections.IEnumerator PlayRange(AudioSource source, AudioClip clip, float delay, float start, float end)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);
        if (source == null || clip == null)
            yield break;
        source.clip = clip;
        source.time = start > 0f && start < clip.length ? start : 0f;
        float stop = end > source.time && end <= clip.length ? end : clip.length;
        float duration = stop - source.time;
        source.Play();
        yield return new WaitForSeconds(duration);
        if (source != null && source.clip == clip)
            source.Stop();
    }
}
