using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.InputSystem;
using Debug = UnityEngine.Debug; // ¯eby Unity nie myli³o Debug z System.Diagnostics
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
    [SerializeField] public bool facingRight = true;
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
    [Header("UI Settings")]
    [SerializeField] protected HealthBar healthBar;       // Dla Bossa (Pasek)
    [SerializeField] public HealthHeartSystem heartSystem; // Dla Gracza (Serca)
    [SerializeField] private Light DircetionalLight;
    [Header("Jump Settings")] // Opcjonalnie dla porz¹dku
    [SerializeField] private float timeBetweenJumps = 0.2f; // Czas blokady (np. 0.2s)
    private float lastJumpTime;
    private Stopwatch jumpStopwatch = new Stopwatch();
    [SerializeField] private float attackDuration = 0.4f; // Czas trwania animacji ataku (dopasuj "na oko")
    [SerializeField] protected FloatingHealthBar enemyMiniBar; // NOWE: Dla zwyk³ych wrogów (Ma³y pasek)
    [Header("Lighting System")]
    [SerializeField] private float lightTransitionSpeed = 2.0f; // Prêdkoœæ zmiany œwiat³a
    private float defaultSunIntensity; // Zapamiêtana jasnoœæ s³oñca
    private float flashlightIntensity = 9.37f; // Zapamiêtana jasnoœæ latarki
    private Coroutine lightingCoroutine; // ¯eby nie nak³ada³y siê zmiany
    private float posX;
    protected virtual void Awake()


    {
        if (healthBar != null)
        {
            healthBar.SetMaxHealth(MAXHealth);
        }
        if (heartSystem != null)
        {
            heartSystem.InitializeHearts(MAXHealth);
        }
        if (enemyMiniBar != null)
        {
            enemyMiniBar.UpdateHealthBar(currentHealth, MAXHealth);
        }
        if (DircetionalLight != null) defaultSunIntensity = DircetionalLight.intensity;

        if (LightPoint != null)
        {
            // Pobieramy jasnoœæ jak¹ ustawi³eœ w Inspektorze dla latarki
            flashlightIntensity = LightPoint.intensity;
            // I wy³¹czamy j¹ na start (¿eby nie œwieci³a na zewn¹trz)
            LightPoint.intensity = 0;
            LightPoint.enabled = false;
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
        posX = tr.transform.position.x;

        CanRun = true;
        CanJump = true;
    }


    // Update is called once per frame
    protected virtual void Update()
    {
        if (tr.position.x != posX) { tr.position.Set(posX, tr.position.y, tr.position.z); }
        if (healthBar != null) healthBar.SetHealth(currentHealth);
        Vector2 input = MoveAction.ReadValue<Vector2>();
        float horizontal = input.x;
        Vector3 velocity = new Vector3(0f, 0f, horizontal) * Walkspeed;

        HandleMovement(velocity);
        if (MainMenuAction.WasPressedThisFrame())
        {
            mainMenuPanel.SetActive(true);
            Time.timeScale = 0f;
        }
        if (mainMenuPanel.active==false) Time.timeScale = 1f;
        if (IsOnWall)
        {
            // Zdejmij grawitacjê, ¿eby nie spada³ szybko
            rb.useGravity = false;

            // Opcjonalnie: Powolne zsuwanie siê (Wall Slide)
            // Jeœli nie skaczemy, wymuœ sta³¹, powoln¹ prêdkoœæ w dó³
            if (!IsJumping)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, -0.5f, rb.linearVelocity.z);
            }
        }
        else
        {
            // Przywróæ grawitacjê jak nie jest na œcianie
            rb.useGravity = true;
        }

        // Obs³uga samej rotacji (zawsze blokuj rotacjê fizyczn¹, ¿eby postaæ siê nie przewraca³a)
        rb.constraints = RigidbodyConstraints.FreezeRotation;


        //if (tr.position.y < 0) { LightPoint.enabled = true; DircetionalLight.enabled = false; }
        //else { LightPoint.enabled = false; DircetionalLight.enabled = true; }

        if (jumpAction.WasReleasedThisFrame()) rb.AddForceAtPosition(new Vector3(0, FallingPower, 0), Vector3.up, ForceMode.Impulse);
        /* --- TO WKLEJ --- */
        if (AttackAction.WasPressedThisFrame() && Time.time >= lastAttackTime + attackCooldown)
        {
            // Zamiast robiæ wszystko w Update, odpalamy procedurê
            StartCoroutine(PerformAttack());
            lastAttackTime = Time.time;
        }
        HandleAnimations(horizontal);
        HandleFlip(horizontal);

        if (CanJump && jumpAction.WasPressedThisFrame() &&
                   ((coyoteTimeCounterGround > 0f || coyoteTimeCounterWall > 0f) || DoubleJump == 1) &&
                   Time.time >= lastJumpTime + timeBetweenJumps)
        {
            jumpStopwatch.Reset();
            jumpStopwatch.Start();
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
    // Wykrycie wejœcia do jaskini
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Cave")) // Reagujemy na obiekt z tagiem "Cave"
        {
            if (lightingCoroutine != null) StopCoroutine(lightingCoroutine);
            lightingCoroutine = StartCoroutine(FadeLights(true)); // true = wchodzimy do ciemnoœci
        }
    }

    // Wykrycie wyjœcia z jaskini
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Cave"))
        {
            if (lightingCoroutine != null) StopCoroutine(lightingCoroutine);
            lightingCoroutine = StartCoroutine(FadeLights(false)); // false = wychodzimy na s³oñce
        }
    }

    // P³ynne przejœcie œwiat³a
    // Podmieñ ca³¹ metodê FadeLights na tê wersjê:
    private IEnumerator FadeLights(bool enterCave)
    {
        float targetSun = enterCave ? 0f : defaultSunIntensity;
        float targetFlashlight = enterCave ? flashlightIntensity : 0f;

        // Nowe: Docelowa jasnoœæ otoczenia (0.2 to lekki mrok, 1.0 to jasny dzieñ)
        float targetAmbient = enterCave ? 0.2f : 1.0f;

        if (enterCave && LightPoint != null) LightPoint.enabled = true;

        float t = 0f;
        float startSun = DircetionalLight != null ? DircetionalLight.intensity : 0;
        float startFlash = LightPoint != null ? LightPoint.intensity : 0;
        float startAmbient = RenderSettings.ambientIntensity; // Pobieramy aktualne otoczenie

        while (t < 1f)
        {
            t += Time.deltaTime * lightTransitionSpeed;

            if (DircetionalLight != null)
                DircetionalLight.intensity = Mathf.Lerp(startSun, targetSun, t);

            if (LightPoint != null)
                LightPoint.intensity = Mathf.Lerp(startFlash, targetFlashlight, t);

            // Nowe: P³ynna zmiana jasnoœci otoczenia (¿eby nie by³o smo³y)
            RenderSettings.ambientIntensity = Mathf.Lerp(startAmbient, targetAmbient, t);

            yield return null;
        }

        if (!enterCave && LightPoint != null) LightPoint.enabled = false;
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
       

        // --- TWOJA ORYGINALNA LOGIKA SKOKU ---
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
        // 4. KONIEC POMIARU I LOGOWANIE
        jumpStopwatch.Stop();

        // Wynik w milisekundach (z du¿¹ precyzj¹)
        Debug.Log($"[PERFORMANCE] Czas wykonania logiki Jump(): {jumpStopwatch.Elapsed.TotalMilliseconds} ms");
        Debug.Log($"[PERFORMANCE] Czas w tickach procesora: {jumpStopwatch.ElapsedTicks} ticks");
    }
    /* --- TO WKLEJ --- */
    private IEnumerator PerformAttack()
    {
        // 1. Zablokuj ruch i w³¹cz animacjê
        DisableMovement();

        // 2. Zadaj obra¿enia (mo¿esz tu dodaæ ma³e opóŸnienie, np. 0.1s, jeœli cios nie jest natychmiastowy)
        DamageTargets();

        // 3. Czekaj tyle, ile trwa atak (niezale¿nie od tego czy gracz trzyma przycisk)
        yield return new WaitForSeconds(attackDuration);

        // 4. Odblokuj ruch
        EnableMovement();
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

                // USUWAMY FreezeAll. Zamiast tego resetujemy prêdkoœæ, ¿eby nie uderzyæ z impetem.
                rb.linearVelocity = Vector3.zero;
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
            IsOnWall = false;
            rb.useGravity = true; // Upewnij siê, ¿e grawitacja wraca po oderwaniu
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
        if (heartSystem != null)
        {
            heartSystem.UpdateHearts(currentHealth); // Aktualizuj serca (Gracz)
        }

        if (healthBar != null)
        {
            healthBar.SetHealth(currentHealth); // Aktualizuj pasek (Boss)
        }
        if (enemyMiniBar != null)
        {
            enemyMiniBar.UpdateHealthBar(currentHealth, MAXHealth);
        }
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
        currentHealth = newMaxHealth;

        if (healthBar != null) { healthBar.SetMaxHealth(MAXHealth); healthBar.SetHealth(currentHealth); }
        if (heartSystem != null) { heartSystem.InitializeHearts(MAXHealth); }

        // NOWE: Reset paska dla wroga
        if (enemyMiniBar != null)
        {
            enemyMiniBar.UpdateHealthBar(currentHealth, MAXHealth);
        }
    }


}
