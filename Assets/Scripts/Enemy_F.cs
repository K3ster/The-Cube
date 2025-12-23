using UnityEngine;
using System.Collections;

public class Enemy_F : Enemy
{
    private bool isStunned = false;
    private Coroutine stunCoroutine; // Zmienna do przechowywania konkretnej korutyny stuna

    protected override void Awake()
    {
        base.Awake();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.linearDamping = 1f;
        }
    }

    protected override void Update()
    {
        if (isStunned) return;
        base.Update();
    }

    public override void TakeDamage(Transform attacker)
    {
        // 1. Wywo³aj bazê (tu uruchamia siê zmiana koloru i fizyczne odepchniêcie)
        base.TakeDamage(attacker);

        if (currentHealth > 0)
        {
            // 2. Zamiast StopAllCoroutines(), zatrzymujemy tylko poprzedni stun (jeœli trwa)
            if (stunCoroutine != null)
            {
                StopCoroutine(stunCoroutine);
            }

            // 3. Uruchamiamy nowy stun i zapisujemy go do zmiennej
            stunCoroutine = StartCoroutine(StunRoutine());
        }
    }

    private IEnumerator StunRoutine()
    {
        isStunned = true;

        // Czas trwania og³uszenia
        yield return new WaitForSeconds(0.5f);

        // Wyzerowanie pêdu
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        isStunned = false;
        stunCoroutine = null; // Czyœcimy referencjê po zakoñczeniu
    }
}