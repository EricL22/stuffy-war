using UnityEngine;

public class GiantUnitController : UnitController
{
    // Update is called once per frame
    protected void Update()
    {
        if (!isAttacking)
        {
            // Giants are always in attack mode
            if (target == null || InvalidTarget(target))
            {
                MoveToTarget(new Vector3(-garrisonXPos, transform.position.y, transform.position.z));
                DetectEnemies();
            }
            else
            {
                if (TargetIsWithinRangeOfAnyAttack())
                {
                    ValidateTargetingRotation();
                    HandleAttack();
                }
                else
                    MoveToTarget(target);
            }
        }
    }

    public override void RegisterForRows() { } // must include to prevent being registered for defensive rows
    public override void UnregisterForRows() { }

    protected override bool InvalidTarget(Transform target)
    {
        return target.GetComponent<IDamageable>().GetHealth() <= 0
            || target.GetComponent<UnitController>() != null && target.GetComponent<UnitController>().inGarrison;
    }

    protected override bool TargetIsWithinRangeOfAttack(Attack a)
    {
        if (unit.health > 100)
            return base.TargetIsWithinRangeOfAttack(a);
        return Mathf.Abs(transform.position.x - target.position.x) < a.range * 1.5f;
    }
}
