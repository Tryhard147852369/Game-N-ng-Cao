using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Boss tuần tra, phát hiện người chơi, áp sát và tấn công.
public class EnemyCombat : MonoBehaviour
{
    [Header("Tham chiếu")]
    public NavMeshAgent agent;
    public Animator animator;
    public Transform player;
    [Header("Cấu hình Phạm vi")]
    public float detectRadius = 10f;
    public float loseRadiusMultiplier = 1.3f;
    public float attackRange = 3.5f;
    [Header("Cấu hình Tốc độ")]
    public float patrolSpeed = 2.0f;
    public float runSpeed = 4.5f;
    [Header("Cấu hình Damage & Hitbox Tấn công")]
    public float attackDamage = 20f;
    public float damageInterval = 0.5f; // Thời gian (giây) giữa các lần gây sát thương liên tục
    public Collider attackHitbox;
    private float nextDamageTime = 0f;
    [Header("Cấu hình Âm thanh (Audio)")]
    public AudioSource audioSource;
    public AudioClip scratchSound;
    public AudioClip rageSound;
    [Header("Cấu hình Gizmos")]
    public bool showGizmosAlways = true;
    public Color detectRangeColor = new Color(1f, 0.92f, 0.016f, 1f);
    public Color loseRangeColor = new Color(1f, 0.6f, 0f, 0.8f);
    public Color attackRangeColor = new Color(1f, 0.2f, 0.2f, 1f);
    public float gizmoYOffset = 0.05f;
    private NewEnemyHealth healthScript;
    private bool hasTriggeredRageOnce = false;
    private bool isDead = false;
    private bool isCombatActive = false;
    private bool isPlayerInZone = false;
    private AudioClip amplifiedRageSound;
    public bool IsCombatActive => isCombatActive;

#region AUDIO CONTROL
    public void PlayRageSound()
    {
        if (audioSource == null || rageSound == null || isDead) return;
        audioSource.clip = GetAmplifiedRageSound();
        audioSource.time = 0f;
        audioSource.Play();
    }

    private AudioClip GetAmplifiedRageSound()
    {
        if (amplifiedRageSound != null) return amplifiedRageSound;

        int channels = rageSound.channels;
        int firstSample = Mathf.FloorToInt(rageSound.frequency * 0.08f);
        int sampleCount = rageSound.samples - firstSample;
        if (sampleCount <= 0) return rageSound;

        float[] samples = new float[sampleCount * channels];
        if (!rageSound.GetData(samples, firstSample)) return rageSound;
        for (int i = 0; i < samples.Length; i++)
            samples[i] = Mathf.Clamp(samples[i] * 1.5f, -1f, 1f);

        amplifiedRageSound = AudioClip.Create("BossRoar_Amplified", sampleCount, channels, rageSound.frequency, false);
        amplifiedRageSound.SetData(samples, 0);
        return amplifiedRageSound;
    }

    public void PlayScratchSound()
    {
        if (audioSource != null && scratchSound != null && !isDead)
            audioSource.PlayOneShot(scratchSound, 2f);
    }

    public void StopRageSound()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }

#endregion
    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
        if (animator == null)
            animator = GetComponent<Animator>();
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        healthScript = GetComponent<NewEnemyHealth>();
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
                player = p.transform;
        }

        // Đảm bảo Hitbox luôn tắt lúc bắt đầu
        if (attackHitbox != null)
            attackHitbox.enabled = false;
        if (agent != null)
        {
            agent.speed = patrolSpeed;
            agent.stoppingDistance = 0.5f;
        }

        StartCoroutine(MainStateController());
    }

    void Update()
    {
        if (isDead)
            return;
        CheckPlayerDistance();
    }

    // Kiểm tra xem Animator có đang thực sự ở trạng thái tấn công (attack1 hoặc attack2) hay không
    public bool IsAttacking()
    {
        if (animator == null)
            return false;
        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
        return info.IsName("attack1") || info.IsName("attack2");
    }

    IEnumerator MainStateController()
    {
        while (!isDead)
        {
            if (player == null || !player.gameObject.activeInHierarchy)
            {
                FreezeAgentOnce();
                yield return null;
                continue;
            }

            if (!isPlayerInZone)
            {
                isCombatActive = false;
                yield return StartCoroutine(PatrolOutsideRoutine());
            }
            else
            {
                yield return StartCoroutine(FullCombatSequence());
            }

            yield return null;
        }
    }

    IEnumerator PatrolOutsideRoutine()
    {
        SetMovementState(1); // Walk1
        if (animator != null)
            animator.SetBool("isRunning", false);
        UnfreezeAgent(patrolSpeed);
        Vector3 patrolPoint = GetOptimalPatrolPoint();
        SafeSetDestination(patrolPoint);
        while (!isPlayerInZone && !isDead && player != null)
        {
            if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh && !agent.pathPending)
            {
                if (agent.remainingDistance <= 0.4f || agent.velocity.sqrMagnitude < 0.05f)
                {
                    SetMovementState(0); // Idle1
                    yield return new WaitForSeconds(1.5f);
                    if (isPlayerInZone || isDead)
                        break;
                    SetMovementState(1);
                    patrolPoint = GetOptimalPatrolPoint();
                    SafeSetDestination(patrolPoint);
                }
            }

            yield return null;
        }
    }

    private IEnumerator FullCombatSequence()
    {
        isCombatActive = true;
        if (!hasTriggeredRageOnce)
            yield return PlayFirstRage();
        while (isPlayerInZone && player != null && player.gameObject.activeInHierarchy && !isDead)
        {
            if (Vector3.Distance(transform.position, player.position) > attackRange)
                yield return ApproachPlayer();
            if (!isPlayerInZone || isDead || player == null || !player.gameObject.activeInHierarchy)
                break;
            // Hết nhịp đuổi mà vẫn xa thì tiếp tục đuổi, không đánh vào không khí.
            if (Vector3.Distance(transform.position, player.position) > attackRange)
            {
                yield return null;
                continue;
            }

            yield return AttackPlayer();
            yield return new WaitForSeconds(0.2f);
        }

        isCombatActive = false;
    }

    private IEnumerator PlayFirstRage()
    {
        hasTriggeredRageOnce = true;
        FreezeAgentOnce();
        if (animator != null)
        {
            animator.SetBool("isRunning", false);
            SetMovementState(0);
            animator.SetTrigger("RageTrigger");
        }

        PlayRageSound();
        yield return null;
        if (animator != null)
            animator.ResetTrigger("RageTrigger");
        yield return WaitRageComplete("Rage");
        StopRageSound();
    }

    private IEnumerator ApproachPlayer()
    {
        bool running = Random.value > 0.5f;
        UnfreezeAgent(running ? runSpeed : patrolSpeed);
        SetMovementState(1);
        if (animator != null)
            animator.SetBool("isRunning", running);
        float timer = 0f;
        while (player != null && player.gameObject.activeInHierarchy && isPlayerInZone && !isDead && timer < 3f)
        {
            if (Vector3.Distance(transform.position, player.position) <= attackRange)
                yield break;
            SafeSetDestination(player.position);
            timer += Time.deltaTime;
            yield return null;
        }
    }

    private IEnumerator AttackPlayer()
    {
        FreezeAgentOnce();
        SmoothLookAtPlayer(15f);
        int index = Random.Range(1, 3);
        if (animator != null)
        {
            animator.SetBool("isRunning", false);
            SetMovementState(0);
            animator.SetInteger("AttackIndex", index);
            animator.SetTrigger("Attack");
        }

        yield return WaitAndInstantlyTransition("attack" + index);
    }

    public void OnGetHit()
    {
        if (isDead)
            return;
        if (!isPlayerInZone)
        {
            isPlayerInZone = true;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (attackHitbox != null && attackHitbox.enabled && IsAttacking() && other.CompareTag("Player"))
        {
            if (Time.time >= nextDamageTime)
            {
                nextDamageTime = Time.time + damageInterval;
                var playerHealth = other.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(attackDamage);
                }
            }
        }
    }

    public void TriggerDeath()
    {
        if (isDead)
            return;
        isDead = true;
        // Dừng âm thanh gầm ngay lập tức nếu chết giữa chừng
        StopRageSound();
        if (healthScript != null)
            healthScript.isInvulnerable = false;
        StopAllCoroutines();
        if (attackHitbox != null)
            attackHitbox.enabled = false;
        if (agent != null)
        {
            if (agent.isActiveAndEnabled && agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
                agent.ResetPath();
            }

            agent.enabled = false;
        }

        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;
        PlayDeathAnimation();
        enabled = false;
    }

    private void PlayDeathAnimation()
    {
        if (animator != null)
        {
            animator.SetBool("isRunning", false);
            animator.SetInteger("MovementState", 0);
            animator.SetInteger("AttackIndex", 0);
            animator.SetInteger("GetHitIndex", 0);
            animator.ResetTrigger("Attack");
            animator.ResetTrigger("GetHit");
            animator.ResetTrigger("RageTrigger");
            animator.SetTrigger("Die");
            animator.Play("Death2", 0, 0f);
        }
    }

    private IEnumerator WaitRageComplete(string stateName, int layer = 0)
    {
        if (animator == null)
            yield break;
        yield return null;
        float timeout = 0f;
        while (!animator.GetCurrentAnimatorStateInfo(layer).IsName(stateName) && timeout < 0.5f)
        {
            timeout += Time.deltaTime;
            yield return null;
        }

        timeout = 0f;
        while (timeout < 4.0f)
        {
            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(layer);
            if (!info.IsName(stateName) || info.normalizedTime >= 0.98f)
            {
                break;
            }

            timeout += Time.deltaTime;
            yield return null;
        }
    }

    private IEnumerator WaitAndInstantlyTransition(string stateName, int layer = 0)
    {
        if (animator == null || string.IsNullOrEmpty(stateName))
            yield break;
        yield return null;
        float timeout = 0f;
        while (!animator.GetCurrentAnimatorStateInfo(layer).IsName(stateName) && timeout < 0.4f)
        {
            timeout += Time.deltaTime;
            yield return null;
        }

        if (attackHitbox != null && !isDead)
            attackHitbox.enabled = true;
        timeout = 0f;
        bool scratchPlayed = false;
        while (timeout < 3.0f)
        {
            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(layer);
            if (!scratchPlayed && info.IsName(stateName) && info.normalizedTime >= 0.3f)
            {
                PlayScratchSound();
                scratchPlayed = true;
            }
            if (!info.IsName(stateName) || info.normalizedTime >= 0.95f)
            {
                break;
            }

            timeout += Time.deltaTime;
            yield return null;
        }

        if (attackHitbox != null)
            attackHitbox.enabled = false;
    }

    void CheckPlayerDistance()
    {
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            if (isPlayerInZone)
            {
                isPlayerInZone = false;
                hasTriggeredRageOnce = false;
            }

            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        if (!isPlayerInZone && distance <= detectRadius)
        {
            isPlayerInZone = true;
        }
        else if (isPlayerInZone && distance > detectRadius * loseRadiusMultiplier)
        {
            isPlayerInZone = false;
            hasTriggeredRageOnce = false;
        }
    }

    Vector3 GetOptimalPatrolPoint()
    {
        Vector3 randomDirection = Random.insideUnitSphere * 12f;
        randomDirection += transform.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, 12f, NavMesh.AllAreas))
        {
            return hit.position;
        }

        return transform.position;
    }

    public void SmoothLookAtPlayer(float turnSpeed)
    {
        if (player == null)
            return;
        Vector3 lookDir = player.position - transform.position;
        lookDir.y = 0;
        if (lookDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * turnSpeed);
        }
    }

    void SetMovementState(int state)
    {
        if (animator != null)
            animator.SetInteger("MovementState", state);
    }

    void FreezeAgentOnce()
    {
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            if (agent.hasPath)
                agent.ResetPath();
        }
    }

    void UnfreezeAgent(float moveSpeed)
    {
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh && !isDead)
        {
            agent.isStopped = false;
            agent.updateRotation = true;
            agent.speed = moveSpeed;
        }
    }

    void SafeSetDestination(Vector3 destination)
    {
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.SetDestination(destination);
        }
    }

    private void OnDrawGizmos()
    {
        if (showGizmosAlways)
            DrawGroundRanges();
    }

    private void OnDrawGizmosSelected()
    {
        if (!showGizmosAlways)
            DrawGroundRanges();
    }

    private void DrawGroundRanges()
    {
        Vector3 groundCenter = transform.position + Vector3.up * gizmoYOffset;
        Gizmos.color = detectRangeColor;
        DrawWireDisk(groundCenter, detectRadius);
        Gizmos.color = loseRangeColor;
        DrawWireDisk(groundCenter, detectRadius * loseRadiusMultiplier);
        Gizmos.color = attackRangeColor;
        DrawWireDisk(groundCenter, attackRange);
    }

    private void DrawWireDisk(Vector3 center, float radius)
    {
        int segments = 48;
        float angleStep = 360f / segments;
        Vector3 prevPoint = center + new Vector3(radius, 0, 0);
        for (int i = 1; i <= segments; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 nextPoint = center + new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
            Gizmos.DrawLine(prevPoint, nextPoint);
            prevPoint = nextPoint;
        }
    }

    public void EnableAttackHitbox()
    {
        if (attackHitbox != null && !isDead)
            attackHitbox.enabled = true;
    }

    public void DisableAttackHitbox()
    {
        if (attackHitbox != null)
            attackHitbox.enabled = false;
    }
}
