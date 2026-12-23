using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController3D_WASD : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;
    public VirtualJoystick joystick;
    public Animator anim;

    [Header("Audio")]
    public AudioSource sfxSource;   // Прыжок, рывок (PlayOneShot)
    public AudioSource moveSource;  // Шаги / бег (Loop)
    public AudioClip walkSound;     // Звук ходьбы
    public AudioClip runSound;      // Звук бега
    public AudioClip jumpSound;     // Звук прыжка (только 1-й прыжок)
    public AudioClip dashSound;     // Звук рывка

    [Header("Movement")]
    public float moveSpeed = 6f;
    public float rotationSpeed = 15f;

    [Header("Jump / Double Jump")]
    public float jumpHeight = 1.6f;
    public float gravity = -25f;
    public int maxAirJumps = 1;
    public float coyoteTime = 0.12f;

    [Header("Dash")]
    public float dashSpeed = 18f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 1f;

    private CharacterController cc;
    private float verticalVelocity;
    private int airJumpCount;
    private bool isGrounded;
    private float coyoteTimer;

    private bool isDashing;
    private float dashTimeLeft;
    private float dashCooldownLeft;
    private Vector3 dashDirection;

    private bool jumpButtonPressed = false;
    private bool dashButtonPressed = false;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        // Загружаем сохранённую громкость
        AudioVolume.Load();
    }

    public void OnJumpButton() { jumpButtonPressed = true; }
    public void OnDashButton() { dashButtonPressed = true; }

    void Update()
    {
        // ==========================================
        // 1. ВВОД (Джойстик или WASD)
        // ==========================================
        float h = 0f;
        float v = 0f;
        bool usingJoystick = false;

        if (joystick != null)
        {
            Vector2 joyInput = joystick.InputDirection;
            if (joyInput.magnitude > 0.1f)
            {
                h = joyInput.x;
                v = joyInput.y;
                usingJoystick = true;
            }
        }

        if (!usingJoystick)
        {
            h = Input.GetAxisRaw("Horizontal");
            v = Input.GetAxisRaw("Vertical");
        }

        // ==========================================
        // 2. НАПРАВЛЕНИЕ ДВИЖЕНИЯ
        // ==========================================
        Vector3 moveDir = Vector3.zero;
        if (cameraTransform != null)
        {
            Vector3 camForward = cameraTransform.forward; camForward.y = 0f; camForward.Normalize();
            Vector3 camRight = cameraTransform.right; camRight.y = 0f; camRight.Normalize();
            moveDir = (camForward * v) + (camRight * h);
        }
        else
        {
            moveDir = new Vector3(h, 0f, v);
        }

        if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();

        // ==========================================
        // 3. ЗЕМЛЯ И ТАЙМЕРЫ
        // ==========================================
        isGrounded = cc.isGrounded;
        if (isGrounded)
        {
            airJumpCount = 0;
            coyoteTimer = coyoteTime;
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }

        if (dashCooldownLeft > 0f) dashCooldownLeft -= Time.deltaTime;

        // ==========================================
        // 4. ПРЫЖОК И ДВОЙНОЙ ПРЫЖОК
        // ==========================================
        if ((Input.GetButtonDown("Jump") || jumpButtonPressed) && !isDashing)
        {
            if (coyoteTimer > 0f)
            {
                DoJump(true); // Первый прыжок — со звуком
                coyoteTimer = 0f;
            }
            else if (airJumpCount < maxAirJumps)
            {
                DoJump(false); // Двойной прыжок — без звука
                airJumpCount++;
            }
        }

        // ==========================================
        // 5. РЫВОК
        // ==========================================
        if ((Input.GetKeyDown(KeyCode.LeftShift) || dashButtonPressed) && dashCooldownLeft <= 0f && !isDashing)
        {
            StartDash(moveDir);
        }

        // ==========================================
        // 6. ПОВОРОТ
        // ==========================================
        Vector3 faceDir = isDashing ? dashDirection : moveDir;
        if (faceDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(faceDir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }

        // ==========================================
        // 7. ДВИЖЕНИЕ
        // ==========================================
        if (isDashing)
        {
            dashTimeLeft -= Time.deltaTime;
            cc.Move(dashDirection * dashSpeed * Time.deltaTime);

            if (dashTimeLeft <= 0f) StopDash();
        }
        else
        {
            Vector3 horizontalMove = moveDir * moveSpeed;

            if (isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = horizontalMove + Vector3.up * verticalVelocity;
            cc.Move(velocity * Time.deltaTime);
        }

        // ==========================================
        // 8. АНИМАЦИИ
        // ==========================================
        if (anim != null)
        {
            anim.SetFloat("Speed", moveDir.magnitude);
            anim.SetBool("IsGrounded", isGrounded);
            anim.SetBool("IsDashing", isDashing);
        }

        // ==========================================
        // 9. ГРОМКОСТЬ И ЗВУКИ ШАГОВ / БЕГА (от 2-го ползунка)
        // ==========================================
        if (sfxSource != null) sfxSource.volume = AudioVolume.Sfx;
        if (moveSource != null) moveSource.volume = 0.5f * AudioVolume.Sfx;

        UpdateMovementSound(moveDir.magnitude, isGrounded, isDashing);

        jumpButtonPressed = false;
        dashButtonPressed = false;
    }

    void UpdateMovementSound(float moveMagnitude, bool grounded, bool dashing)
    {
        if (moveSource == null) return;

        if (!grounded || dashing || moveMagnitude < 0.1f)
        {
            if (moveSource.isPlaying) moveSource.Stop();
            return;
        }

        bool isRunning = moveMagnitude > 0.6f;
        AudioClip clipToPlay = isRunning ? runSound : walkSound;

        if (clipToPlay == null) clipToPlay = runSound;
        if (clipToPlay == null) clipToPlay = walkSound;

        if (clipToPlay == null)
        {
            if (moveSource.isPlaying) moveSource.Stop();
            return;
        }

        moveSource.loop = true;
        moveSource.pitch = isRunning ? 1f : 0.85f;

        if (moveSource.clip != clipToPlay)
        {
            moveSource.clip = clipToPlay;
            moveSource.Play();
        }
        else if (!moveSource.isPlaying)
        {
            moveSource.Play();
        }
    }

    void DoJump(bool playSound)
    {
        verticalVelocity = Mathf.Sqrt(-2f * gravity * jumpHeight);
        if (anim != null) anim.SetTrigger("Jump");

        if (playSound && sfxSource != null && jumpSound != null)
            sfxSource.PlayOneShot(jumpSound, AudioVolume.Sfx);
    }

    void StartDash(Vector3 moveDir)
    {
        isDashing = true;
        dashTimeLeft = dashDuration;
        dashCooldownLeft = dashCooldown;

        dashDirection = (moveDir.sqrMagnitude > 0.01f) ? moveDir.normalized : transform.forward;
        verticalVelocity = 0f;

        if (sfxSource != null && dashSound != null)
            sfxSource.PlayOneShot(dashSound, AudioVolume.Sfx);
    }

    void StopDash()
    {
        isDashing = false;
    }
}