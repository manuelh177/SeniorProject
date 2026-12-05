using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    [SerializeField] private float peckDuration = 0.4f;

    // Walking audio settings.
    [Header("Walking Audio")]
    [SerializeField] private AudioSource walkingAudioSource;
    [SerializeField] private float walkStepInterval = 0.4f;
    [SerializeField] private float sprintStepInterval = 0.25f;

    private float footstepTimer;

    private Rigidbody2D rb;
    private Vector2 movement;
    private Vector2 dashDirection;

    private bool isSprinting;
    private bool isDashing;

    private float dashTimer;
    private float cooldownTimer;

    // Shared player data used to retrieve purchased upgrades.
    private PlayerData playerData;
    private Animator anim;
    private SpriteRenderer sprite;
    private string currentAnim;
    private float peckAnim;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        playerData = PlayerData.GetOrCreate();
    }

    void Update()
    {
        // Read movement input
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        movement = new Vector2(horizontal, vertical).normalized;

        // Sprint input
        isSprinting = Input.GetKey(KeyCode.LeftShift);

        // Update cooldown timer
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        // Start dash when Space is pressed
        if (Input.GetKeyDown(KeyCode.Space) &&
            !isDashing &&
            cooldownTimer <= 0f &&
            movement != Vector2.zero)
        {
            StartDash();
        }

        // Update dash duration
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;

            if (dashTimer <= 0f)
            {
                isDashing = false;
            }
        }

        UpdateAnimation();

        // Walking audio.
        UpdateFootsteps();
    }

    // Plays footsteps while walking or sprinting.
    private void UpdateFootsteps()
    {
        if (walkingAudioSource == null)
            return;

        // Do not play footsteps while idle, dashing or paused.
        if (movement == Vector2.zero ||
            isDashing ||
            Time.timeScale == 0f)
        {
            footstepTimer = 0f;

            if (walkingAudioSource.isPlaying)
                walkingAudioSource.Stop();

            return;
        }

        footstepTimer -= Time.deltaTime;

        if (footstepTimer <= 0f)
        {
            walkingAudioSource.Play();

            // Sprinting produces more frequent footsteps.
            footstepTimer = isSprinting
                ? sprintStepInterval
                : walkStepInterval;
        }
    }

    void UpdateAnimation()
    {
        if (anim == null) return;

        if (peckAnim > 0f)
        {
            peckAnim -= Time.deltaTime;

            if (peckAnim > 0f) return;

            currentAnim = "";
        }

        // Pick the animation: idle, walk or run.
        string newAnim = "idle";

        if (movement != Vector2.zero)
        {
            newAnim = (isSprinting || isDashing) ? "run" : "walk";
        }

        // Only switch when the animation changes.
        if (newAnim != currentAnim)
        {
            anim.Play(newAnim);
            currentAnim = newAnim;
        }

        // Face the direction the player is moving.
        if (sprite != null && movement.x != 0)
        {
            sprite.flipX = movement.x < 0;
        }
    }

    public void PlayPeck()
    {
        if (anim == null) return;

        anim.Play("peck", 0, 0f);
        currentAnim = "peck";
        peckAnim = peckDuration;
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            // Dash overrides normal movement.
            // Agility does not affect dash speed.
            rb.linearVelocity = dashDirection * dashSpeed;
        }
        else
        {
            // Normal walking or sprinting.
            float currentSpeed = isSprinting
                ? sprintSpeed
                : moveSpeed;

            // Apply the player's Agility upgrade bonus.
            currentSpeed *= GetAgilityMultiplier();

            rb.linearVelocity = movement * currentSpeed;
        }
    }

    // Each Agility level increases walking and sprinting
    // speed by 5% of the original movement speed.
    private float GetAgilityMultiplier()
    {
        int agilityLevel = Mathf.Clamp(
            playerData.GetSkillLevel("agility"), 0, 5);

        return 1f + (agilityLevel * 0.05f);
    }

    void StartDash()
    {
        isDashing = true;

        // Save the direction when dash begins.
        dashDirection = movement;

        // Reset timers.
        dashTimer = dashDuration;
        cooldownTimer = dashCooldown;
    }
}