using UnityEngine;

public class Enemy : Entity
{
    public GameObject pointA;
    public GameObject pointB;
    private Transform currentPoint;
    private bool playerDetected;

    protected override void Awake()
    {
        base.Awake();
        // Zabezpieczenie: jeœli nie przypiszesz punktów, wróg nie wywali b³êdu
        if (pointA != null) currentPoint = pointA.transform;
    }

    protected override void Update()
    {
        if (currentPoint == null) return;

        // 1. SprawdŸ, czy dotarliœmy do celu i ewentualnie go zmieñ
        FlipOnPoint();

        // 2. Oblicz wektor do AKTUALNEGO celu
        Vector3 directionToTarget = currentPoint.position - transform.position;

        // 3. Ustal logiczny kierunek (tylko na podstawie pozycji celu)
        // Jeœli cel jest na Z wiêkszym ni¿ my -> idziemy w "prawo" (+Z)
        if (directionToTarget.z > 0)
            facingRight = true;
        else
            facingRight = false;

        // 4. Ustaw wektor prêdkoœci na podstawie flagi facingRight
        if (facingRight)
            velocity = new Vector3(0f, 0f, 1) * Walkspeed;
        else
            velocity = new Vector3(0f, 0f, -1) * Walkspeed;

        // 5. Wykonaj ruch i animacje
        HandleMovement(velocity);

        // Przekazujemy 1 lub -1 do blend tree animacji
        anim.SetFloat("XVelocity", velocity.z);

        HandleAttack();

        // 6. OBS£UGA ROTACJI (Obrót Absolutny)
        // Usuwamy st¹d HandleFlip(), bo ono k³óci siê z poni¿szym kodem.
        // Ustawiamy rotacjê "na twardo" w zale¿noœci od flagi facingRight.
        if (facingRight)
        {
            // Obrót w prawo (wartoœci z Twojego kodu)
            tr.rotation = new Quaternion(0, -0.707106829f, 0, 0.707106829f);
        }
        else
        {
            // Obrót w lewo
            tr.rotation = new Quaternion(0, 0.707106829f, 0, 0.707106829f);
        }
    }

    public void FlipOnPoint()
    {
        // U¿ywamy Mathf.Abs, ¿eby ignorowaæ ró¿nice wysokoœci (Y)
        float distanceZ = Mathf.Abs(transform.position.z - currentPoint.position.z);

        // Zwiêkszy³em dystans do 0.5f - przy 0.1f postaæ mog³a "przeskoczyæ" punkt w jednej klatce i iœæ dalej
        if (distanceZ < 0.5f)
        {
            if (currentPoint == pointA.transform)
            {
                currentPoint = pointB.transform;
                Debug.Log("Dotar³em do A -> Idê do B");
                // NIE ustawiamy tu facingRight, Update sam to obliczy w nastêpnej klatce!
            }
            else if (currentPoint == pointB.transform)
            {
                currentPoint = pointA.transform;
                Debug.Log("Dotar³em do B -> Idê do A");
            }
        }
    }

    protected override void HandleMovement(Vector3 velocity)
    {
        base.HandleMovement(velocity);
    }

    protected override void HandleAttack()
    {
        if (attackPoint == null) return;

        playerDetected = Physics.CheckSphere(attackPoint.position, attackRadius, whatIsTarget);

        if (playerDetected)
        {
            anim.SetTrigger("attack");
            CanRun = false;
        }
        else
        {
            CanRun = true;
        }
    }

    public override void DamageTargets()
    {
        base.DamageTargets();
    }

    // Rysowanie sfer w edytorze, ¿eby widzieæ gdzie s¹ punkty
    private void OnDrawGizmos()
    {
        if (pointA != null) Gizmos.DrawWireSphere(pointA.transform.position, 0.5f);
        if (pointB != null) Gizmos.DrawWireSphere(pointB.transform.position, 0.5f);
        if (attackPoint != null) Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}