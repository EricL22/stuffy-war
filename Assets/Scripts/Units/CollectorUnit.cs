using UnityEngine;

public class CollectorUnit : Unit
{
    public int bagCapacity = 100;
    public int currentBag = 0;
    public int miningAmount = 10;  // Amount of energy gathered per mining cycle

    public float depositXPos = -33f;

    new void Start()
    {
        base.Start();
        if (uc.team == Team.Enemy) depositXPos = -depositXPos;
        else
        {
            bagCapacity += PlayerData.instance.energyCapBonus;
            miningAmount += PlayerData.instance.energyRateBonus;
        }
    }

    void Update()
    {
        bool hasReachedDepositPoint = depositXPos <= 0f
            ? transform.position.x <= depositXPos
            : transform.position.x >= depositXPos;

        // Check if the Collector is at or beyond the deposit position
        if (hasReachedDepositPoint && currentBag > 0)
        {
            DepositEnergy();
        }
    }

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

        EnergySource closestEnergySource = null;
        float closestDistance = float.MaxValue;

        // If there are any colliders, try to interact with the first one
        foreach (Collider2D collider in colliders)
        {
            // Skip colliders belonging to this GameObject or its children
            if (collider.gameObject == this.gameObject)
                continue;

            EnergySource energySource = collider.GetComponentInParent<EnergySource>();

            if (energySource != null && energySource.IsAvailable())
            {
                // Calculate distance to the energy source
                float distance = Vector2.Distance(transform.position, collider.transform.parent.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestEnergySource = energySource;
                }
            }
        }

        if (closestEnergySource != null)
        {
            ua.TriggerAnimation("Collect");

            // Mine energy from the source using the CollectorUnit's miningAmount
            int energyToMine = closestEnergySource.Mine(miningAmount, bagCapacity - currentBag);
            currentBag += energyToMine;
        }
    }

    private void DepositEnergy()
    {
        // Find the GameController instance and add energy to playerEnergy
        if (uc.team == Team.Player)
            GameController.instance.playerEnergy += currentBag;
        else
            GameController.instance.enemyEnergy += currentBag;

        // Reset the collector's bag
        currentBag = 0;

        //Debug.Log("Deposited energy at base.");
    }

    protected override void Die()
    {
        if (uc.team == Team.Enemy) GameController.instance.NotifyEnemyCollectorDeath();
        base.Die();
    }
}
