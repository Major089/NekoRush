using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController3D_AD : MonoBehaviour
{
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

    // Внутреннее состояние
    private CharacterController cc;
    private float verticalVelocity;
    private int airJumpCount;
    private bool isGrounded;
    private float coyoteTimer;

    private bool isDashing;
    private float dashTimeLeft;
    private float dashCooldownLeft;
    private float dashDirection;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        // 1. ВВОД (A = -1 влево, D = +1 вправо)
        float h = Input.GetAxisRaw("Horizontal");

        // 2. НАПРАВЛЕНИЕ ДВИЖЕНИЯ (Строго по оси X в мире)
        Vector3 moveDir = new Vector3(h, 0f, 0f);

        // 3. ПРОВЕРКА ЗЕМЛИ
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

        // 4. ТАЙМЕРЫ
        if (dashCooldownLeft > 0f) dashCooldownLeft -= Time.deltaTime;

        // 5. ПРЫЖОК И ДВОЙНОЙ ПРЫЖОК (Пробел)
        if (Input.GetButtonDown("Jump") && !isDashing)
        {
            if (coyoteTimer > 0f)
            {
                DoJump();
                coyoteTimer = 0f;
            }
            else if (airJumpCount < maxAirJumps)
            {
                DoJump();
                airJumpCount++;
            }
        }

        // 6. РЫВОК (Left Shift)
        if (Input.GetKeyDown(KeyCode.LeftShift) && dashCooldownLeft <= 0f && !isDashing)
        {
            StartDash(h);
        }

        // 7. ПОВОРОТ ПЕРСОНАЖА
        // Если идем вправо (D), смотрим вправо. Если влево (A), смотрим влево.
        if (!isDashing && Mathf.Abs(h) > 0.01f)
        {
            Vector3 lookDir = new Vector3(h, 0f, 0f);
            Quaternion targetRot = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }

        // 8. ДВИЖЕНИЕ
        if (isDashing)
        {
            dashTimeLeft -= Time.deltaTime;
            cc.Move(new Vector3(dashDirection, 0f, 0f) * dashSpeed * Time.deltaTime);
            if (dashTimeLeft <= 0f) StopDash();
        }
        else
        {
            // Движение по горизонтали
            Vector3 horizontalMove = moveDir * moveSpeed;

            // Гравитация и прижатие к земле
            if (isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;

            // Итоговое перемещение (X - ходьба, Y - прыжок, Z - всегда 0)
            Vector3 velocity = horizontalMove + Vector3.up * verticalVelocity;
            cc.Move(velocity * Time.deltaTime);
        }
    }

    void DoJump()
    {
        verticalVelocity = Mathf.Sqrt(-2f * gravity * jumpHeight);
    }

    void StartDash(float h)
    {
        isDashing = true;
        dashTimeLeft = dashDuration;
        dashCooldownLeft = dashCooldown;

        // Рывок в сторону движения. Если кнопки не зажаты — рывок туда, куда смотрит персонаж.
        if (Mathf.Abs(h) > 0.01f)
            dashDirection = Mathf.Sign(h);
        else
            dashDirection = transform.forward.x > 0 ? 1f : -1f;

        verticalVelocity = 0f;
    }

    void StopDash()
    {
        isDashing = false;
    }
}