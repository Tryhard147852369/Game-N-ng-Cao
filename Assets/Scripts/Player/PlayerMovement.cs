using UnityEngine;

// Di chuyển, nhảy, trọng lực và âm thanh bước chân.
public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public AudioSource runAudioSource;
    public AudioSource walkAudioSource;
    public float speed = 12f;
    public float gravity = -19.62f;
    public float jumpHeight = 1f;
    private Vector3 velocity;
    private bool isGrounded;
    private PlayerStamina stamina;
    void Start()
    {
        stamina = GetComponent<PlayerStamina>();
        if (controller == null)
            controller = GetComponent<CharacterController>();
        // Tự động tắt NavMeshAgent trên Player để không bị xung đột nẩy vị trí Y
        UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null)
        {
            agent.enabled = false;
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f || controller == null || !controller.enabled)
            return;
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0f)
            velocity.y = -2f;
        Vector3 move = ReadMoveInput();
        if (Cursor.lockState == CursorLockMode.Locked && Input.GetButtonDown("Jump") && isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        velocity.y += gravity * Time.deltaTime;
        float moveSpeed = GetMoveSpeed(move);
        bool moving = move.sqrMagnitude > 0.01f && isGrounded;
        bool running = moving && (stamina != null ? stamina.IsSprinting : Input.GetKey(KeyCode.LeftShift));
        UpdateMovementAudio(runAudioSource, running);
        UpdateMovementAudio(walkAudioSource, moving && !running);
        controller.Move((move * moveSpeed + velocity) * Time.deltaTime);
    }

    private Vector3 ReadMoveInput()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
            return Vector3.zero;
        // Hướng đi luôn song song mặt đất, kể cả khi camera nhìn lên/xuống.
        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized;
        return Vector3.ClampMagnitude(right * Input.GetAxis("Horizontal") + forward * Input.GetAxis("Vertical"), 1f);
    }

    private void OnDisable()
    {
        UpdateMovementAudio(runAudioSource, false);
        UpdateMovementAudio(walkAudioSource, false);
    }

    private void UpdateMovementAudio(AudioSource source, bool shouldPlay)
    {
        if (source == null)
            return;
        if (shouldPlay && !source.isPlaying)
            source.Play();
        else if (!shouldPlay && source.isPlaying)
            source.Stop();
    }

    private float GetMoveSpeed(Vector3 move)
    {
        if (stamina == null)
            return speed;
        // Chỉ chạy nhanh khi đang di chuyển, chạm đất và đóng Balo.
        bool run = move.sqrMagnitude > .01f && isGrounded && Input.GetKey(KeyCode.LeftShift) && Cursor.lockState == CursorLockMode.Locked;
        return speed * stamina.UpdateSprint(run, Time.deltaTime);
    }
}
