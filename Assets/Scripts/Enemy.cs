using System.Runtime.CompilerServices;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class Enemy : Entity
{
    
    [SerializeField] new bool facingRight = false;
    public GameObject pointA;
    public GameObject pointB;
    private Transform currentPoint;
    private bool playerDetected;
    protected override void Awake()
    {
        base.Awake();
        currentPoint=pointA.transform;
    }

    protected override void Update()
    {
        Vector3 point = currentPoint.position - transform.position;
        if(currentPoint==pointA.transform)
        {
            facingRight = false;
        }
        else if(currentPoint==pointB.transform)
        {
            
            facingRight = true;
        }
        if(Vector3.Distance(transform.position,currentPoint.position)<0.1f && currentPoint == pointA.transform)
        {
            currentPoint = pointB.transform;
        }
        if (Vector3.Distance(transform.position, currentPoint.position) < 0.1f && currentPoint == pointB.transform)
        {
            currentPoint = pointA.transform;
        }

            if (facingRight)
            velocity = new Vector3(0f, 0f, 1) * Walkspeed;
        else
            velocity = new Vector3(0f, 0f, -1) * Walkspeed;

        HandleMovement(velocity);
        HandleAnimations(velocity.z);
        anim.SetFloat("XVelocity", velocity.z);
        HandleFlip(velocity.z);
        HandleAttack();
        if(facingRight)
            tr.rotation = new Quaternion(0, -0.707106829f, 0, 0.707106829f);
        else
            tr.rotation = new Quaternion(0, 0.707106829f, 0, 0.707106829f);
    }
    
    protected override void HandleMovement(Vector3 velocity)
    {
        
        base.HandleMovement(velocity);
    }
    public void TakeDamage()
    {
        base.TakeDamage(tr);
    }

    protected override void HandleAttack()
    {
        playerDetected = Physics.CheckSphere(attackPoint.position, attackRadius, whatIsTarget);

        if (playerDetected) { 
            anim.SetTrigger("attack"); 
            CanRun = false; 
        }
        else CanRun = true;
    }
    protected override void OnCollisionEnter(Collision collision)
    {

    }


    public override void DamageTargets()
    { 
        base.DamageTargets();

    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(pointA.transform.position, 0.1f);
        Gizmos.DrawWireSphere(pointB.transform.position, 0.1f);
    }
}
