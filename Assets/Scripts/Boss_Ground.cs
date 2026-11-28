using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_Ground : Enemy
{
    [Header("Ustawienia Bossa")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float runSpeed = 4f;

    [Header("Ataki")]
    [SerializeField] private float globalAttackCooldown = 2f; // To zostaje dla ataków specjalnych
    [SerializeField] private float meleeAttackCooldown = 0.8f; // NOWE: Krótka przerwa dla ataku z bliska
    [SerializeField] private float minRangeForWave = 3f;
    [SerializeField] private float heightThresholdForAir = 2.5f;

    [Header("Prefaby Ataków")]
    [SerializeField] private GameObject groundFireEffectPrefab; // Prefab wybuchu z ziemi (Fala)
    [SerializeField] private GameObject airProjectilePrefab;    // Prefab kuli ognia (Strza³ w górê)
    [SerializeField] private Transform firePoint;               // Punkt, z którego wylatuj¹ ataki

    private Transform targetPlayer;
    private bool isActivated = false;
    private float attackTimer = 0f;
    private bool isPerformingSpecialAttack = false; // Blokada ruchu podczas specjali
    [SerializeField] private GameObject Portal; // Prefab wybuchu z ziemi (Fala)

    // Dodaj to do zmiennych klasy Boss_Ground
    private List<GameObject> groundFirePool = new List<GameObject>();
    [SerializeField] private int poolSize = 5; // Ile pocisków trzymaæ w gotowoœci
    protected override void Awake()
    {
        base.Awake();
        InitializePool();
    }

    // Metoda wype³niaj¹ca basen na starcie
    private void InitializePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(groundFireEffectPrefab);
            obj.SetActive(false); // Wy³¹czamy je na start
            groundFirePool.Add(obj);
        }
    }

    // Metoda wyci¹gaj¹ca obiekt z basenu
    private GameObject GetPooledFireEffect()
    {
        // 1. Szukamy nieaktywnego
        foreach (GameObject obj in groundFirePool)
        {
            if (!obj.activeInHierarchy) return obj;
        }

        // 2. Jeœli nie ma wolnych -> KONIECZNIE stwórz nowy (Expandable Pool)
        // Bez tego Boss siê zatnie, jeœli zabraknie pocisków!
        GameObject newObj = Instantiate(groundFireEffectPrefab);
        newObj.SetActive(false);
        groundFirePool.Add(newObj);
        return newObj;
    }

    protected override void Die()
    {
                base.Die();
        // Tworzymy portal po œmierci bossa
        if (Portal != null)
        {
            Portal.SetActive(true);
        }
    }
    protected override void Update()
    {
        // Licznik cooldownu
        if (attackTimer > 0) attackTimer -= Time.deltaTime;
        if (healthBar != null) healthBar.SetHealth(currentHealth);
        if (!isActivated)
        {
            // Faza 1: Patrol i szukanie gracza
            DetectPlayer();
            base.Update();
        }
        else
        {
            // Faza 2: Walka
            if (targetPlayer == null) return;

            // Jeœli wykonuje specjalny atak (fala/strza³), stój w miejscu
            if (isPerformingSpecialAttack)
            {
                HandleAnimations(0); // Idle
                return;
            }

            CombatLogic();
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
                isActivated = true;
                // Nadpisujemy prêdkoœæ standardow¹ prêdkoœci¹ biegow¹ bossa
                Walkspeed = runSpeed;
                Debug.Log("BOSS: Gracz namierzony!");
                break;
            }
        }
    }

    private void CombatLogic()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, targetPlayer.position);
        float heightDiff = targetPlayer.position.y - transform.position.y;
        float horizontalDist = Mathf.Abs(targetPlayer.position.z - transform.position.z);

        // A. KIERUNEK
        Vector3 direction = targetPlayer.position - transform.position;
        if (direction.z > 0) facingRight = true;
        else facingRight = false;

        if (facingRight) tr.rotation = new Quaternion(0, -0.707106829f, 0, 0.707106829f);
        else tr.rotation = new Quaternion(0, 0.707106829f, 0, 0.707106829f);


        // B. DECYZJA O ATAKU
        if (attackTimer <= 0)
        {
            // Atak Powietrzny
            if (heightDiff > heightThresholdForAir)
            {
                StartCoroutine(PerformAirAttack());
                return;
            }

            // --- TU JEST ZMIANA ---
            // Zamiast sprawdzaæ (distance <= attackRadius), sprawdzamy czy jest fizycznie blisko (np. 1.3m)
            // Dziêki temu Boss zaatakuje, nawet jak fizyka go blokuje, a AttackRadius pozostaje ma³y (0.39).
            float meleeTriggerRange = 1.3f;

            if (distanceToPlayer <= meleeTriggerRange || horizontalDist < 1.0f)
            {
                PerformMeleeAttack();
                return;
            }

            // Fala Uderzeniowa
            if (distanceToPlayer > minRangeForWave && distanceToPlayer < detectionRange)
            {
                StartCoroutine(PerformWaveAttack());
                return;
            }
        }

        // C. RUCH
        if (!isPerformingSpecialAttack)
        {
            if (facingRight) velocity = new Vector3(0f, 0f, 1) * Walkspeed;
            else velocity = new Vector3(0f, 0f, -1) * Walkspeed;

            // Zatrzymaj siê trochê wczeœniej ni¿ punkt ataku, ¿eby nie wpychaæ siê w gracza
            // U¿ywamy meleeTriggerRange jako punktu odniesienia do zatrzymania
            if (distanceToPlayer > 1.2f)
            {
                HandleMovement(velocity);
                HandleAnimations(velocity.z);
                anim.SetFloat("XVelocity", facingRight ? 1f : -1f);
            }
            else
            {
                HandleAnimations(0);
            }
        }
    }

    // --- ATAK 1: MELEE ---
    private void PerformMeleeAttack()
    {
        Debug.Log("BOSS: Atak Wrêcz!");
        anim.SetTrigger("attack");
        // U¿ywamy krótszego czasu, ¿eby boss szybciej ponowi³ atak
        attackTimer = meleeAttackCooldown;
    }

    // --- ATAK 2: FALA LAVA BUBBLES (Pionowe wybicia z ziemi) ---
    private IEnumerator PerformWaveAttack()
    {
        isPerformingSpecialAttack = true;
        attackTimer = globalAttackCooldown;
        anim.SetTrigger("attack2");
        yield return new WaitForSeconds(0.3f); // Chwila na animacjê zamachu

        Vector3 forwardDir = facingRight ? Vector3.forward : Vector3.back;
        float floorY = transform.position.y;

        for (float i = 1; i <= 3; i = i + 0.5f)
        {
            Vector3 spawnPosition = transform.position + (forwardDir * (i * 1.8f));
            spawnPosition.y = floorY;

            GameObject projectile = GetPooledFireEffect();

            if (projectile != null)
            {
                projectile.transform.position = spawnPosition;
                projectile.SetActive(true); 

                Projectile_Arc arcScript = projectile.GetComponent<Projectile_Arc>();
                if (arcScript != null)
                {
                    arcScript.Setup(spawnPosition, 2f, 1.0f); 
                }
            }
            else
            {
                Debug.LogWarning("BOSS: Brak wolnych pocisków w puli!");
            }

            yield return new WaitForSeconds(0.3f);
        }

        yield return new WaitForSeconds(0.5f);

        isPerformingSpecialAttack = false;
    }

    // --- ATAK 3: KULA OGNIA (Air) ---
    private IEnumerator PerformAirAttack()
    {
        isPerformingSpecialAttack = true;
        attackTimer = globalAttackCooldown;
        Debug.Log("BOSS: Atak w powietrze!");
        anim.SetTrigger("attack3"); // Opcjonalna animacja ataku w górê

        yield return new WaitForSeconds(0.3f); // Chwila na animacjê zamachu

        if (airProjectilePrefab != null && firePoint != null)
        {
            GameObject projectile = Instantiate(airProjectilePrefab, firePoint.position, Quaternion.identity);
            projectile.transform.Rotate(Vector3.up, -90f); // Obrót, jeœli potrzebny
            // Logika lotu pocisku
            Vector3 dirToPlayer = (targetPlayer.position - firePoint.position).normalized;
            ProjectileMover mover = projectile.GetComponent<ProjectileMover>();

            if (mover != null)
            {
                mover.Setup(dirToPlayer, 5f); // Prêdkoœæ 10
            }
            else
            {
                // Fallback jeœli nie ma skryptu: dodaj si³ê
                Rigidbody rbProj = projectile.GetComponent<Rigidbody>();
                if (rbProj) rbProj.linearVelocity = dirToPlayer * 5f;
            }
        }

        yield return new WaitForSeconds(0.5f);
        isPerformingSpecialAttack = false;
    }

    // Wizualizacja w edytorze
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, minRangeForWave);
    }
    private void OnDrawGizmos()
    {
        if (pointA != null) Gizmos.DrawWireSphere(pointA.transform.position, 0.5f);
        if (pointB != null) Gizmos.DrawWireSphere(pointB.transform.position, 0.5f);
        if (attackPoint != null) Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}