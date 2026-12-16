using UnityEngine;

public class Entity_AnimationEvents : MonoBehaviour
{
    private Entity entity;

    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }

    public void DamageTargets() => entity.DamageTargets();
    private void disableMovementAndJump() => entity.EnableMovement(false);
    private void enableMovementAndJump() => entity.EnableMovement(true);
}
