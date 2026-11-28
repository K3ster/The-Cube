using UnityEngine;

public class Enemy_Chaser : Enemy
{
    [Header("Ustawienia Poœcigu")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float stopChaseRange = 15f;
    [SerializeField] private float stopDistanceUnderPlayer = 0.5f;

    [Header("Czujniki Terenu (Sensors)")]
    [SerializeField] private LayerMask groundLayer; // WA¯NE: Ustaw to na warstwê, po której siê chodzi!
    [SerializeField] private float gapCheckOffset = 1.0f; // Jak daleko przed sob¹ szuka dziury
    [SerializeField] private float platformCheckDistance = 2.5f; // Jak daleko szuka platformy w górze

    [Header("Ustawienia Skoku")]
    [SerializeField] private float jumpReactionMin = 0.1f;
    [SerializeField] private float jumpReactionMax = 0.4f;
    private float nextJumpTime = 0f;

    private Transform targetPlayer;
    private bool isChasing = false;

    protected override void Update()
    {
        // Logika wykrywania i poœcigu bez zmian
        if (!isChasing) DetectPlayer();
        else
        {
            if (Vector3.Distance(transform.position, targetPlayer.position) > stopChaseRange) StopChasing();
        }

        if (isChasing && targetPlayer != null)
        {
            ChaseLogic();
        }
        else
        {
            base.Update();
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
                break;
            }
        }
    }

    private void StopChasing()
    {
        isChasing = false;
        targetPlayer = null;
    }

    private void ChaseLogic()
    {
        float distanceZ = targetPlayer.position.z - transform.position.z;

        // 1. Dead Zone (¿eby nie drga³ w miejscu)
        if (Mathf.Abs(distanceZ) < stopDistanceUnderPlayer)
        {
            velocity = Vector3.zero;
            HandleAnimations(0);

            // Nawet stoj¹c w miejscu, sprawdzaj czy nie trzeba wskoczyæ wy¿ej do gracza
            if (targetPlayer.position.y > transform.position.y + 1.5f) HandleSmartJump();

            HandleAttack();
            return;
        }

        // 2. Ustal kierunek i ruch
        facingRight = distanceZ > 0;
        float chaseSpeed = Walkspeed * 1.2f;

        velocity = (facingRight ? Vector3.forward : Vector3.back) * chaseSpeed;
        HandleMovement(velocity);

        // 3. Animacje i obrót
        HandleAnimations(velocity.z);
        anim.SetFloat("XVelocity", facingRight ? 1f : -1f);
        tr.rotation = facingRight ? new Quaternion(0, -0.707106829f, 0, 0.707106829f) : new Quaternion(0, 0.707106829f, 0, 0.707106829f);

        // 4. Akcje
        HandleAttack();
        HandleSmartJump();
    }

    // --- NOWA INTELIGENTNA LOGIKA SKOKU ---
    private void HandleSmartJump()
    {
        if (!IsGrounded || Time.time < nextJumpTime) return;

        // Kierunek "przód" dla wroga
        Vector3 forwardDir = facingRight ? Vector3.forward : Vector3.back;
        Vector3 feetPos = transform.position + Vector3.up * 0.1f;
        Vector3 headPos = transform.position + Vector3.up - new Vector3(0f, 0.5f, 0f);

        bool needToJump = false;

        // A. WYKRYWANIE PRZEPAŒCI (GAP CHECK)
        // Sprawdzamy punkt przed nami (gapCheckOffset) i strzelamy w dó³.
        // Jeœli promieñ NIE trafi w ziemiê -> przed nami jest dziura!
        Vector3 gapCheckOrigin = transform.position + (forwardDir * gapCheckOffset) + (Vector3.up * 0.5f);

        // Raycast w dó³. Max dystans np. 2.0f. Jeœli nie trafi -> brak pod³ogi.
        if (!Physics.Raycast(gapCheckOrigin, Vector3.down, 2.0f, groundLayer))
        {
            // Debug.Log("PRZEPAŒÆ! SKACZÊ!");
            needToJump = true;
        }

        // B. WYKRYWANIE PLATFORMY NAD G£OW¥ (PLATFORM CHECK)
        // Strzelamy promieniem 45 stopni w górê-przód
        Vector3 lookUpDir = (forwardDir + Vector3.up).normalized;

        if (Physics.Raycast(headPos, lookUpDir, platformCheckDistance, groundLayer))
        {
            // Widzê platformê, ale czy gracz tam jest?
            if (targetPlayer.position.y > transform.position.y + 0.5f)
            {
                // Debug.Log("PLATFORMA WY¯EJ! SKACZÊ!");
                needToJump = true;
            }
        }

        // C. ZWYK£Y SKOK ZA GRACZEM (jeœli jest po prostu wysoko, np. na tej samej platformie ale na wzniesieniu)
        float heightDiff = targetPlayer.position.y - transform.position.y;
        if (!needToJump && heightDiff > 1.5f && Mathf.Abs(targetPlayer.position.z - transform.position.z) < 4f)
        {
            needToJump = true;
        }

        // WYKONANIE
        if (needToJump)
        {
            Jump();
            // Losowe opóŸnienie, ¿eby szkielety nie skaka³y jak roboty
            nextJumpTime = Time.time + Random.Range(jumpReactionMin, jumpReactionMax);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Rysowanie strefy ataku
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, detectionRange);
        

        // RYSOWANIE CZUJNIKÓW (¿ebyœ widzia³ w edytorze jak to dzia³a)
        Vector3 forwardDir = facingRight ? Vector3.forward : Vector3.back;

        // 1. Wizualizacja wykrywania przepaœci (¯Ó£TA linia w dó³ przed wrogiem)
        Gizmos.color = Color.yellow;
        Vector3 gapOrigin = transform.position + (forwardDir * gapCheckOffset) + (Vector3.up * 0.5f);
        Gizmos.DrawLine(gapOrigin, gapOrigin + Vector3.down * 2.0f);

        // 2. Wizualizacja wykrywania platform (NIEBIESKA linia w górê)
        Gizmos.color = Color.cyan;
        Vector3 headPos = transform.position + Vector3.up - new Vector3(0f,0.5f,0f);
        Vector3 lookUpDir = (forwardDir + Vector3.up).normalized;
        Gizmos.DrawLine(headPos, headPos + lookUpDir * platformCheckDistance);

    }
    private void OnDrawGizmos()
    {
        if (pointA != null) Gizmos.DrawWireSphere(pointA.transform.position, 0.5f);
        if (pointB != null) Gizmos.DrawWireSphere(pointB.transform.position, 0.5f);
        if (attackPoint != null) Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}