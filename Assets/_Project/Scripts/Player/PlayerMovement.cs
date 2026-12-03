
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float walkSpeed = 1.6f;
    [SerializeField] private float runSpeed = 3.0f;
    [SerializeField] private float gravity = -20f;

    [Header("Salto")]
    [SerializeField] private bool allowJump = false;
    [SerializeField] private float jumpHeight = 1.2f;

    [Header("Referencias")]
    [SerializeField] private PlayerStamina stamina;
    [SerializeField] private PlayerCrouch crouch;

    private CharacterController controller;
    private Vector3 velocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (stamina == null)
            stamina = GetComponent<PlayerStamina>();

        if (crouch == null)
            crouch = GetComponent<PlayerCrouch>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        Move();
    }

    /// <summary>
    /// Reinicia la velocidad acumulada del jugador (util al reaparecer o teletransportarse).
    /// </summary>
    public void ResetVelocity()
    {
        velocity = Vector3.zero;
    }

    private void Move()
    {
        if (controller == null)
        {
            controller = GetComponent<CharacterController>();
            if (controller == null) return;
        }

        bool grounded = controller.isGrounded;

        if (grounded && velocity.y < 0)
            velocity.y = -2f;

        Vector2 moveInput = MUUKIA.MUUKIAInput.GetMoveVector();
        float x = moveInput.x;
        float z = moveInput.y;

        Vector3 direction =
            transform.right * x +
            transform.forward * z;

        direction = Vector3.ClampMagnitude(direction, 1f);

        // Correr
        bool crouchedOrCrawling = crouch != null && (crouch.IsCrouching || crouch.IsCrawling);
        bool wantsToRun =
            MUUKIA.MUUKIAInput.IsSprintPressed() &&
            z > 0.1f &&
            direction.sqrMagnitude > 0.01f &&
            !crouchedOrCrawling;

        bool running = wantsToRun &&
            (stamina == null || stamina.TryUse(Time.deltaTime));

        if (!running && stamina != null)
            stamina.Recover(Time.deltaTime);

        float currentSpeed = running ? runSpeed : walkSpeed;

        if (crouch != null)
            currentSpeed *= crouch.CurrentSpeedMultiplier;

        // Movimiento horizontal
        controller.Move(
            direction * currentSpeed * Time.deltaTime
        );

        // Salto (deshabilitado por especificación de escala/realismo salvo override explícito)
        if (allowJump)
        {
            bool canJump = (crouch == null || !crouch.IsCrouching) && (stamina == null || stamina.CanJump);

            if (grounded && MUUKIA.MUUKIAInput.WasJumpPressedThisFrame() && canJump)
            {
                float jumpMultiplier = 1f;
                if (stamina != null)
                {
                    jumpMultiplier = stamina.TryUseJump();
                }

                if (jumpMultiplier > 0.1f)
                {
                    velocity.y = Mathf.Sqrt(
                        jumpHeight * jumpMultiplier * -2f * gravity
                    );
                }
            }
        }

        // Gravedad
        velocity.y += gravity * Time.deltaTime;
        if (velocity.y < -40f) velocity.y = -40f;

        controller.Move(velocity * Time.deltaTime);
    }
}
