using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Entity : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected Rigidbody rb;
    private Collider cl;
    protected Transform tr;
    private PlayerInput xInput;
    private readonly InputActionAsset InputActions;
    private InputAction MoveAction;
    private InputAction jumpAction;
    private InputAction MainMenuAction;
    private InputAction AttackAction;
    protected Animator anim;
    protected SpriteRenderer sr;



    [SerializeField] protected float attackRadius;
    [SerializeField] protected Transform attackPoint;
    [SerializeField] protected LayerMask whatIsTarget;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] protected float Walkspeed = 2;
    [SerializeField] protected float JumpPower = 5;
    [SerializeField] protected float WallJumpPowerUp = 5; 
    [SerializeField] protected float WallJumpPowerLeft = 5;
    [SerializeField] protected float FallingPower = -1;
    protected bool isGrounded;
    private int DoubleJump = 0;
    [SerializeField] protected bool facingRight = true;
    private bool IsJumping;
    [SerializeField] private bool IsOnWall;
    [SerializeField] private float coyoteTime=0.2f;
    private float coyoteTimeCounterGround;
    private float coyoteTimeCounterWall;
    [SerializeField] public int currentHealth;
    [SerializeField] public int MAXHealth = 3;
    public bool died = false;
    protected bool IsAttacking=false;
    protected bool CanJump;
    protected bool CanRun;
    [SerializeField] private Material damageMaterial;
    [SerializeField] private float attackCooldown = 1f; // czas w sekundach
    private float lastAttackTime = -999f;
    [SerializeField] private float damageFeedbackDuration = .2f;
    private Coroutine damageFeedbackCoroutine;
    protected Vector3 velocity;
    private Light LightPoint;
    [SerializeField] private Light DircetionalLight;
    [SerializeField] protected HealthBar healthBar;
    [Header("Jump Settings")] // Opcjonalnie dla porz¹dku
    [SerializeField] private float timeBetweenJumps = 0.2f; // Czas blokady (np. 0.2s)
    private float lastJumpTime;

    protected virtual void Awake()
    {
        if (healthBar != null)
        {
            healthBar.SetMaxHealth(MAXHealth);
        } 

        currentHealth = MAXHealth;
        MoveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        AttackAction = InputSystem.actions.FindAction("Attack");
        MainMenuAction = InputSystem.actions.FindAction("MainMenu");
        anim = GetComponentInChildren<Animator>();
        LightPoint = GetComponentInChildren<Light>();
        rb = GetComponent<Rigidbody>();
        tr = GetComponent<Transform>();
        cl = GetComponent<Collider>();
        xInput = GetComponent<PlayerInput>();
        MoveAction.Enable();
        sr = GetComponentInChildren<SpriteRenderer>();
    }


    // Update is called once per frame
    protected virtual void Update()
    {
        if (healthBar != null) healthBar.SetHealth(currentHealth);
        Vector2 input = MoveAction.ReadValue<Vector2>();
        float horizontal = input.x;
        Vector3 velocity = new Vector3(0f, 0f, horizontal) * Walkspeed;

        HandleMovement(velocity);
        if (MainMenuAction.WasPressedThisFrame())
        {
            mainMenuPanel.SetActive(true);
        }
        if (IsOnWall && DircetionalLight!= null)
        {
            if (horizontal != 0)
            {
                rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
            }
            else
            {
                rb.constraints = RigidbodyConstraints.FreezeAll;
            }
        }
        else if (!IsOnWall && !isGrounded && DircetionalLight != null) 
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }

        if (tr.position.y < 0) { LightPoint.enabled = true; DircetionalLight.enabled = false; }
        else { LightPoint.enabled = false; DircetionalLight.enabled = true; }

        if (jumpAction.WasReleasedThisFrame()) rb.AddForceAtPosition(new Vector3(0, FallingPower, 0), Vector3.up, ForceMode.Impulse);
        if (AttackAction.WasPressedThisFrame() && Time.time >= lastAttackTime + attackCooldown)
        {
            DisableMovement();
            DamageTargets();
            lastAttackTime = Time.time;
        }
        else if (AttackAction.WasReleasedThisFrame())
        {
            EnableMovement();
        }
        HandleAnimations(horizontal);
        HandleFlip(horizontal);

        if (CanJump && jumpAction.WasPressedThisFrame() &&
                   ((coyoteTimeCounterGround > 0f || coyoteTimeCounterWall > 0f) || DoubleJump == 1) &&
                   Time.time >= lastJumpTime + timeBetweenJumps)
        {
            Jump();
            lastJumpTime = Time.time; // Zapisujemy czas skoku
        }

        // Logika liczników Coyote Time
        if (isGrounded) coyoteTimeCounterGround = coyoteTime;
        else coyoteTimeCounterGround -= Time.deltaTime;

        if (IsOnWall) coyoteTimeCounterWall = coyoteTime;
        else coyoteTimeCounterWall -= Time.deltaTime;
    }
    protected virtual void HandleAttack()
    {
        IsAttacking = true;
    }
    public void EnableMovement()
    {
        IsAttacking = false; CanJump = true;
        CanRun = true;
    }
    public void DisableMovement()
    {
        HandleAttack();
        CanJump = false;
        CanRun = false;


    }
    protected virtual void HandleFlip(float horizontal)
    {
        if (horizontal > 0 && facingRight == false) { transform.Rotate(0, 180, 0); facingRight = true; }
        else if (horizontal < 0 && facingRight == true) { transform.Rotate(0, 180, 0); facingRight = false; }
    }
    protected virtual void HandleAnimations(float horizontal)
    {
        bool isMoving = horizontal != 0f;
        anim.SetBool("IsRunning", isMoving);
        anim.SetBool("IsJumping", IsJumping);
        anim.SetBool("IsGrounded", IsGrounded);
        anim.SetBool("IsOnWall", IsOnWall);
        anim.SetFloat("ZVelocity", horizontal);
        anim.SetBool("IsAttacking", IsAttacking);
        
    }
    protected virtual void HandleMovement(Vector3 velocity)
    {
        if (!IsGrounded && CanRun) rb.MovePosition(rb.position + velocity / 2 * Time.deltaTime);
        else if (CanRun) rb.MovePosition(rb.position + velocity * Time.deltaTime);
        else if (!CanRun) rb.MovePosition(rb.position);
    }
    protected virtual void Die()
    {
        rb.useGravity = true;
        anim.enabled = false;
        cl.enabled = false;
        died = true;
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 2, 0);
        rb.AddForceAtPosition(new Vector3(0, 1f, 0), Vector3.down, ForceMode.Impulse);
        if(this.CompareTag("Player"))
        {
            Debug.Log("Gracz zgin¹³");
            UnityEngine.SceneManagement.SceneManager.LoadScene("Game Over");
        }
        else
        {
            Debug.Log("Wróg zgin¹³");
            if (WaveManager.instance != null)
            {
                WaveManager.instance.EnemyDefeated();
            }
        }
    }


    public virtual void DamageTargets()
    {
        Debug.Log("DamageTargets aktywne");
        Collider[] enemyColliders = Physics.OverlapSphere(attackPoint.position, attackRadius,whatIsTarget);

        foreach (Collider enemy in enemyColliders)
        {
            Debug.Log("Atakuje "+ enemy.name);
            Entity TargetScript = enemy.GetComponent<Entity>();
            TargetScript.TakeDamage(tr);
        }
        
    }
    protected virtual void Jump()
    {
        if ((IsOnWall || coyoteTimeCounterWall > 0f) && !isGrounded)
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            IsJumping = false;
            DoubleJump++;

            coyoteTimeCounterWall = 0f; 
            

            if (coyoteTimeCounterWall == coyoteTime)
            { 

                float tempCoyote = IsOnWall ? coyoteTime : coyoteTimeCounterWall; 

                if (!facingRight) { rb.AddForceAtPosition(new Vector3(0, WallJumpPowerUp, WallJumpPowerLeft), transform.position, ForceMode.Impulse); }
                else { rb.AddForceAtPosition(new Vector3(0, WallJumpPowerUp, -WallJumpPowerLeft), transform.position, ForceMode.Impulse); }
            }
            else
            {
                if (facingRight) { rb.AddForceAtPosition(new Vector3(0, WallJumpPowerUp, WallJumpPowerLeft), transform.position, ForceMode.Impulse); }
                else { rb.AddForceAtPosition(new Vector3(0, WallJumpPowerUp, -WallJumpPowerLeft), transform.position, ForceMode.Impulse); }
            }
        }
        else if ((DoubleJump <= 2) && !IsOnWall)
        {
            DoubleJump++;

            if (DoubleJump == 1)
            {
                // Pierwszy skok - standardowy
                rb.AddForceAtPosition(new Vector3(0, JumpPower, 0), Vector3.up, ForceMode.Impulse);
                IsJumping = true;
            }
            else if (DoubleJump == 2)
            {
               Vector3 vel = rb.linearVelocity;
                vel.y = 0;
                rb.linearVelocity = vel;

                rb.AddForceAtPosition(new Vector3(0, JumpPower, 0), Vector3.up, ForceMode.Impulse);

                IsJumping = true;
            }
        }
    }


    private IEnumerator DamageFeedback()
    {
        Material originalMaterial = sr.material;
        sr.material = damageMaterial;
        yield return new WaitForSeconds(damageFeedbackDuration);
        sr.material = originalMaterial;
    }
    protected virtual void OnCollisionEnter(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            Vector3 normal = contact.normal;
            if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            Debug.Log("Dotkniêto pod³ogi!");
            DoubleJump = 0;
            IsJumping = false;

        }
        if (collision.gameObject.CompareTag("Wall") && this.gameObject.CompareTag("Player"))
        {
            IsOnWall = true;
            rb.constraints = RigidbodyConstraints.FreezeAll;
                if (Vector3.Dot(normal, Vector3.forward) > 0.5f)
                {
                    //facingRight = false;
                    Debug.Log("Kolizja z LEWEJ strony postaci (czyli +Z)");
                }
                else if (Vector3.Dot(normal, Vector3.back) > 0.5f)
                {
                    //facingRight= true;
                    Debug.Log("Kolizja z PRAWEJ strony postaci (czyli -Z)");
                }
            }

        }
    }

    protected virtual void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            Debug.Log("Opuœci³ pod³ogê!");

        }
        if (collision.gameObject.CompareTag("Wall"))
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            IsOnWall = false;
        }
    }
    public virtual bool IsGrounded
    {
        get { return isGrounded; }
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }

    public virtual void TakeDamage(Transform attacker)
    {
        
        currentHealth = currentHealth - 1;
        PlayDamageFeedback();
        if (currentHealth <= 0)
        {
            Die();

        }
        else
        {
            if (attacker.position.z < tr.position.z) { rb.AddForceAtPosition(new Vector3(0, WallJumpPowerUp / 2f, WallJumpPowerLeft / 2f), transform.position, ForceMode.Impulse); }
            else { rb.AddForceAtPosition(new Vector3(0, WallJumpPowerUp / 2f, -WallJumpPowerLeft / 2f), transform.position, ForceMode.Impulse); }
        }


    }
    protected virtual void PlayDamageFeedback()
    {
        if (damageFeedbackCoroutine != null)
        {
            StopCoroutine(damageFeedbackCoroutine);
        }
        StartCoroutine(DamageFeedback());
    }
    // Metoda do ustawiania statystyk z poziomu WaveManagera
    public void SetupEnemy(int newMaxHealth)
    {
        MAXHealth = newMaxHealth;
        currentHealth = newMaxHealth; // Resetujemy obecne ¿ycie do nowego maksa

        if (healthBar != null)
        {
            healthBar.SetMaxHealth(MAXHealth);
            healthBar.SetHealth(currentHealth);
        }
    }
}
