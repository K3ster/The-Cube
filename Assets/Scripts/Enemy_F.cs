using UnityEngine;
using System.Collections;
using TMPro;

public class Enemy_F : Enemy
{
    private bool isStunned = false;
    private Coroutine stunCoroutine;
    protected float Y;


    protected override void Update()
    {
        // --- POPRAWKA 1 ---
        // Jeœli wróg nie ¿yje, przerywamy Update.
        // Dziêki temu base.Update() nie odpala rb.MovePosition,
        // wiêc grawitacja (w³¹czona w Die) mo¿e œci¹gn¹æ obiekt w dó³.
        if (died) rb.constraints=RigidbodyConstraints.None;
        if (isStunned) return;
        base.Update();
        
        // ------------------
    }

    public override void TakeDamage(Transform attacker)
    {
        base.TakeDamage(attacker);

        // Jeœli wróg wci¹¿ ¿yje -> logika Stuna
        if (currentHealth > 0)
        {
            if (stunCoroutine != null)
            {
                StopCoroutine(stunCoroutine);
            }
            stunCoroutine = StartCoroutine(StunRoutine());
        }
        else
        {
            // --- POPRAWKA 2 (Opcjonalna) ---
            // Jeœli umar³, zerujemy opór powietrza, ¿eby spad³ naturalnie (szybciej)
            if (rb != null) rb.linearDamping = 0.05f;
        }
    }

    private IEnumerator StunRoutine()
    {
        isStunned = true;
        yield return new WaitForSeconds(0.5f);

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.AddForceAtPosition(new Vector3(0, 1f, 0), Vector3.down, ForceMode.Impulse);
        }

        isStunned = false;
        stunCoroutine = null;
    }

    private void OnDrawGizmos()
    {
        if (pointA != null) Gizmos.DrawWireSphere(pointA.transform.position, 0.5f);
        if (pointB != null) Gizmos.DrawWireSphere(pointB.transform.position, 0.5f);
        if (attackPoint != null) Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}