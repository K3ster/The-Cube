using UnityEngine;

public class Boss_AnimationEvents : MonoBehaviour
{
    private Boss_Ground entity;

    private void Awake()
    {
        entity = GetComponentInParent<Boss_Ground>();
    }
    public void DamageTargets() => entity.DamageTargets();
    public void DisableMovement() => entity.DisableMovement();
    public void EnableMovement() => entity.EnableMovement();
}
