using UnityEngine;

public class Entity_AnimationEvents : MonoBehaviour
{
    private Entity entity;

    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }
    public void DamageTargets() => entity.DamageTargets();
    public void DisableMovement() => entity.DisableMovement();
    public void EnableMovement() => entity.EnableMovement();
}
