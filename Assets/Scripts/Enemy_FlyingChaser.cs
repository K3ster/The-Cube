using UnityEngine;

public class Enemy_FlyingChaser : Enemy
{
    [Header("Ustawienia Latanie")]
    [SerializeField] private float flySpeed = 3f;
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float stopDistance = 0.5f; // Jak blisko podlatuje do gracza

    private Transform targetPlayer;
    private bool isActivated = false; // Flaga: czy ju¿ raz zobaczy³ gracza?

    protected override void Awake()
    {
        base.Awake();

        // Wy³¹czamy grawitacjê dla jednostki lataj¹cej
        if (rb != null)
        {
            rb.useGravity = false;
            rb.linearDamping = 1f; // Stabilizacja w powietrzu
        }
    }

    protected override void Update()
    {
        // Jeœli wróg JESZCZE nigdy nie zosta³ aktywowany (nie widzia³ gracza)
        if (!isActivated || currentHealth<0)
        {
            DetectPlayer();
            base.Update(); // Wykonuj standardowy patrol A <-> B
        }
        else
        {
            // Jeœli zosta³ ju¿ aktywowany -> NIGDY nie wracaj do patrolu.
            // Wykonuj tylko logikê poœcigu.
            FlyTowardsPlayer();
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
                isActivated = true; // Aktywacja trybu bojowego na sta³e
                Debug.Log("CEL NAMIERZONY! Koniec patrolu.");
                break;
            }
        }
    }

    private void FlyTowardsPlayer()
    {
        // Zabezpieczenie: jeœli gracz zgin¹³ lub znikn¹³ ze sceny
        if (targetPlayer == null)
        {
            velocity = Vector3.zero; // Zatrzymaj siê w miejscu
            return;
        }

        // 1. Oblicz wektor do gracza
        Vector3 direction = targetPlayer.position - transform.position;
        float distance = direction.magnitude;

        // 2. Rotacja (tylko lewo/prawo, ¿eby nie obraca³ siê "g³ow¹ w dó³")
        if (direction.z > 0)
        {
            facingRight = true;
            tr.rotation = new Quaternion(0, -0.707106829f, 0, 0.707106829f);
        }
        else
        {
            facingRight = false;
            tr.rotation = new Quaternion(0, 0.707106829f, 0, 0.707106829f);
        }

        // 3. Ruch
        if (distance > stopDistance)
        {
            Vector3 moveDir = direction.normalized;
            velocity = moveDir * flySpeed;
            rb.MovePosition(rb.position + velocity * Time.deltaTime);
        }
        else
        {
            // Jest blisko gracza - zatrzymaj siê (ale nadal patrz na niego)
            velocity = Vector3.zero;
        }

        // 4. Animacje i Atak
        anim.SetFloat("XVelocity", facingRight ? 1f : -1f);
        HandleAttack();
    }

    // Nadpisujemy HandleAttack z bazy, jeœli jest taka potrzeba
    protected override void HandleAttack()
    {
        base.HandleAttack();
    }

    // private void OnDrawGizmosSelected()
    //{
    //    Gizmos.color = Color.cyan;
    //    Gizmos.DrawWireSphere(transform.position, detectionRange);
    //}
    private void OnDrawGizmos()
    {
        if (pointA != null) Gizmos.DrawWireSphere(pointA.transform.position, 0.5f);
        if (pointB != null) Gizmos.DrawWireSphere(pointB.transform.position, 0.5f);
        if (attackPoint != null) Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}