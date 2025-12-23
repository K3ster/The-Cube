using UnityEngine;

public class Enemy_Chaser : Enemy
{
    [Header("Ustawienia Poœcigu")]
    [SerializeField] private float detectionRange = 6f;
    [SerializeField] private float stopChaseRange = 8f;

    [Header("Ustawienia Skoku")]
    [SerializeField] private float jumpHeightThreshold = 1.5f; // Jak wysoko musi byæ gracz, ¿eby wróg chcia³ skoczyæ
    [SerializeField] private float jumpDistanceMax = 4.0f;     // Maksymalny zasiêg skoku (¿eby nie skaka³ z drugiego koñca mapy)
    [SerializeField] private float jumpDistanceMin = 1.5f;     // MINIMALNY dystans (¿eby nie skaka³ bêd¹c idealnie pod graczem)

    private Transform targetPlayer;
    private bool isChasing = false;

    protected override void Update()
    {
        // 1. Wykrywanie gracza
        if (!isChasing)
        {
            DetectPlayer();
        }
        else
        {
            float distanceToTarget = Vector3.Distance(transform.position, targetPlayer.position);
            if (distanceToTarget > stopChaseRange)
            {
                StopChasing();
            }
        }

        // 2. Wybór zachowania
        if (isChasing && targetPlayer != null)
        {
            ChaseLogic();
        }
        else
        {
            base.Update(); // Patrol A <-> B
        }
    }

    private void DetectPlayer()
    {
        Collider[] hits = Physics.OverlapSphere(attackPoint.position, detectionRange, whatIsTarget);
        foreach (Collider hit in hits)
        {
            Entity potentialTarget = hit.GetComponent<Entity>();
            if (potentialTarget != null && potentialTarget != this)
            {
                targetPlayer = hit.transform;
                isChasing = true;
                Debug.Log("WIDZÊ GRACZA!");
                break;
            }
        }
    }

    private void StopChasing()
    {
        isChasing = false;
        targetPlayer = null;
        Debug.Log("Zgubi³em gracza.");
    }

    private void ChaseLogic()
    {
        // A. Oblicz kierunek
        Vector3 directionToPlayer = targetPlayer.position - transform.position;

        if (directionToPlayer.z > 0) facingRight = true;
        else facingRight = false;

        // B. Ruch
        float chaseSpeed = Walkspeed * 1.2f;
        if (facingRight) velocity = new Vector3(0f, 0f, 1) * chaseSpeed;
        else velocity = new Vector3(0f, 0f, -1) * chaseSpeed;

        HandleMovement(velocity);

        // C. Animacje i Obrót
        HandleAnimations(velocity.z);
        anim.SetFloat("XVelocity", facingRight ? 1f : -1f);

        if (facingRight) tr.rotation = new Quaternion(0, -0.707106829f, 0, 0.707106829f);
        else tr.rotation = new Quaternion(0, 0.707106829f, 0, 0.707106829f);

        // D. Akcje
        HandleAttack();
        HandleJumpLogic();
    }

    private void HandleJumpLogic()
    {
        if (targetPlayer == null) return;

        float heightDifference = targetPlayer.position.y - transform.position.y;
        float horizontalDistance = Mathf.Abs(targetPlayer.position.z - transform.position.z);

        // LOGIKA SKOKU:
        // 1. Gracz musi byæ wy¿ej (heightDifference > jumpHeightThreshold)
        // 2. Gracz musi byæ w zasiêgu skoku (horizontalDistance < jumpDistanceMax)
        // 3. WA¯NE: Nie mo¿emy byæ bezpoœrednio pod graczem (horizontalDistance > jumpDistanceMin)

        bool isTargetHigher = heightDifference > jumpHeightThreshold;
        bool isInJumpRange = horizontalDistance < jumpDistanceMax;
        bool isNotUnderPlatform = horizontalDistance > jumpDistanceMin;

        if (isTargetHigher && isInJumpRange && isNotUnderPlatform && IsGrounded && currentHealth>0)
        {
            // Jeœli te warunki s¹ spe³nione, jesteœmy w idealnej pozycji "po skosie" do skoku
            Jump();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // Wizualizacja strefy skoku (opcjonalne)
        // Zielona linia to min dystans (martwa strefa), Niebieska to max
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.forward * jumpDistanceMin);
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.forward * jumpDistanceMax);
    }
}