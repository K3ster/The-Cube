using UnityEngine;

public class Enemy_Chaser : Enemy
{
    [Header("Ustawienia Poœcigu")]
    [SerializeField] private float detectionRange = 6f;    // Zasiêg wzroku
    [SerializeField] private float stopChaseRange = 8f;    // Dystans, po którym przestaje goniæ
    [SerializeField] private float jumpHeightThreshold = 1.0f; // Minimalna ró¿nica wysokoœci, by skoczyæ
    [SerializeField] private float jumpDistanceThreshold = 3.0f; // Jak blisko musi byæ (poziomo), ¿eby skoczyæ

    private Transform targetPlayer;
    private bool isChasing = false;

    protected override void Update()
    {
        // 1. Próba wykrycia gracza (jeœli jeszcze nie gonimy)
        if (!isChasing)
        {
            DetectPlayer();
        }
        else
        {
            // SprawdŸ czy gracz nie uciek³ za daleko
            float distanceToTarget = Vector3.Distance(transform.position, targetPlayer.position);
            if (distanceToTarget > stopChaseRange)
            {
                StopChasing();
            }
        }

        // 2. Logika Zachowania
        if (isChasing && targetPlayer != null)
        {
            // LOGIKA POŒCIGU (Nadpisuje patrol)
            ChaseLogic();
        }
        else
        {
            // LOGIKA PATROLU (Z klasy Enemy)
            base.Update();
        }
    }

    private void DetectPlayer()
    {
        // Szukamy obiektów na warstwie zdefiniowanej w Entity jako 'whatIsTarget'
        Collider[] hits = Physics.OverlapSphere(attackPoint.position, detectionRange, whatIsTarget);

        foreach (Collider hit in hits)
        {
            // Sprawdzamy, czy to faktycznie Entity (i nie my sami)
            Entity potentialTarget = hit.GetComponent<Entity>();
            if (potentialTarget != null && potentialTarget != this)
            {
                targetPlayer = hit.transform;
                isChasing = true;
                Debug.Log("Zauwa¿y³em gracza! Rozpoczynam poœcig.");
                break; // Znaleziono cel, przerywamy pêtlê
            }
        }
    }

    private void StopChasing()
    {
        isChasing = false;
        targetPlayer = null;
        Debug.Log("Gracz uciek³. Wracam do patrolu.");
    }

    private void ChaseLogic()
    {
        // --- A. KIERUNEK I RUCH ---
        Vector3 directionToPlayer = targetPlayer.position - transform.position;

        // Ustal kierunek patrzenia
        if (directionToPlayer.z > 0)
            facingRight = true;
        else
            facingRight = false;

        // Ustal prêdkoœæ (nieco szybciej ni¿ zwyk³y chód, opcjonalnie)
        float chaseSpeed = Walkspeed * 1.2f;

        if (facingRight)
            velocity = new Vector3(0f, 0f, 1) * chaseSpeed;
        else
            velocity = new Vector3(0f, 0f, -1) * chaseSpeed;

        // Wykonaj ruch
        HandleMovement(velocity);

        // --- B. ANIMACJE I OBRÓT ---
        HandleAnimations(velocity.z);
        anim.SetFloat("XVelocity", facingRight ? 1f : -1f);

        // Sztywny obrót modelu (tak jak w Enemy)
        if (facingRight)
            tr.rotation = new Quaternion(0, -0.707106829f, 0, 0.707106829f);
        else
            tr.rotation = new Quaternion(0, 0.707106829f, 0, 0.707106829f);

        // --- C. ATAK ---
        HandleAttack(); // U¿ywa logiki ataku z Enemy (bazuje na attackRadius)

        // --- D. SKAKANIE NA PLATFORMY ---
        HandleJumpLogic();
    }

    private void HandleJumpLogic()
    {
        // Ró¿nica wysokoœci (Y) i odleg³oœci poziomej (Z)
        float heightDifference = targetPlayer.position.y - transform.position.y;
        float horizontalDistance = Mathf.Abs(targetPlayer.position.z - transform.position.z);

        // Warunki skoku:
        // 1. Gracz jest wy¿ej ni¿ próg (np. na platformie)
        // 2. Gracz jest blisko w poziomie (¿eby nie skakaæ gdy gracz jest 10 metrów dalej na dachu)
        // 3. Jesteœmy na ziemi (IsGrounded z Entity)

        if (heightDifference > jumpHeightThreshold && horizontalDistance < jumpDistanceThreshold && IsGrounded && (currentHealth > 0))
        {
            // Symulujemy naciœniêcie skoku
            // W Entity.Jump() jest logika si³y skoku
            // Musimy zresetowaæ DoubleJump lub pozwoliæ na skok
            Jump();
        }
    }

    // Wizualizacja zasiêgu w edytorze
    private void OnDrawGizmosSelected()
    {
        // Rysuje zasiêg wykrywania (Czerwony)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Rysuje zasiêg zgubienia poœcigu (¯ó³ty)
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stopChaseRange);
    }
}