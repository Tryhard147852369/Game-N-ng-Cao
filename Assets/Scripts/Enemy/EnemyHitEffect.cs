using UnityEngine;

// Tạo tia lửa đỏ nhỏ tại điểm vũ khí chạm quái.
public static class EnemyHitEffect
{
    public static void Play(Vector3 point, Vector3 normal)
    {
        GameObject effect = new GameObject("Enemy Hit Effect");
        effect.transform.position = point;
        if (normal.sqrMagnitude > 0.001f)
        {
            effect.transform.rotation = Quaternion.LookRotation(normal);
        }

        ParticleSystem particles = effect.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = particles.main;
        main.loop = false;
        main.playOnAwake = false;
        main.duration = 0.2f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.15f, 0.32f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 2.4f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.075f);
        main.startColor = new Color(1f, 0.22f, 0.08f);
        main.gravityModifier = 0.15f;
        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 24f;
        shape.radius = 0.03f;
        particles.Emit(12);
        particles.Play();
        Object.Destroy(effect, 0.6f);
    }

    public static void Flash(GameObject target)
    {
        if (target == null)
            return;
        EnemyHitFlash flash = target.GetComponent<EnemyHitFlash>();
        if (flash == null)
            flash = target.AddComponent<EnemyHitFlash>();
        flash.Play();
    }
}
