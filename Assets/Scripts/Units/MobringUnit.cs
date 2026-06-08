using UnityEngine;

public class MobringUnit : Unit
{
    public string targetToAssimilate;
    public GameObject assmilatedUnit;

    public override void PerformAttack(Attack attack)
    {
        // Define the horizontal range (based on attack.range) and vertical range (fixed ±0.5)
        float horizontalRange = attack.range;
        float verticalRange = 0.5f;

        // Get all colliders within a box area based on the range
        Collider2D[] colliders = Physics2D.OverlapBoxAll(
            transform.position, // Center of the box
            new Vector2(horizontalRange * 2, verticalRange * 2), // Width and height of the box
            0f // No rotation
        );

        IDamageable closestUnit = null;
        Unit closestUnitObj = null;
        float closestDistance = float.MaxValue;

        // If there are any colliders, try to interact with the first one
        foreach (Collider2D collider in colliders)
        {
            // Skip colliders belonging to this GameObject or its children
            if (collider.gameObject == this.gameObject)
                continue;

            ITargetable unitController = collider.GetComponentInParent<ITargetable>();

            if (unitController != null && unitController.IsEnemy(uc.team))
            {
                // Calculate distance to the enemy unit
                float distance = Vector2.Distance(transform.position, collider.transform.parent.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestUnit = collider.GetComponentInParent<IDamageable>();
                    closestUnitObj = collider.GetComponentInParent<Unit>();
                }
            }
        }

        if (closestUnit != null)
        {
            AudioManager.instance.PlaySound(attack.attackSound);
            ua.TriggerAnimation(attack.name);

            // Damage the other unit
            if (closestUnitObj != null && closestUnitObj.type == targetToAssimilate)
            {
                closestUnitObj.Kill();
                if (uc.team == Team.Player) GameController.instance.playerPopulation += popUsage;
                else GameController.instance.enemyPopulation += popUsage;
                GameController.instance.SpawnUnit(assmilatedUnit, closestUnitObj.transform.position, uc.team);
            }
            else
                closestUnit.TakeDamage(attack.damage);
        }
    }
}
