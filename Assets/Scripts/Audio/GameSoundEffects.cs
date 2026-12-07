using UnityEngine;

public static class GameSoundEffects
{
    private static AudioClip pickupClip;
    
    private static AudioClip swingClip;

    private static AudioClip healingClip;
private static AudioClip monsterHitClip;

    public static void PlayPickup(Vector3 position)
    {
        Play(ref pickupClip, "SFX/ItemPickupTeam", position, 0.75f);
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
        if (clip == null) clip = Resources.Load<AudioClip>(resourcePath);
        if (clip != null) AudioSource.PlayClipAtPoint(clip, position, volume);
    }
}