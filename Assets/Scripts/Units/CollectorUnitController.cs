using UnityEngine;

public class CollectorUnitController : UnitController
{
    CollectorUnit collectorUnit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    new void Start()
    {
        base.Start();
        collectorUnit = unit as CollectorUnit;
    }

    // Update is called once per frame
    void Update()
    {
        Command usedCommand = team == Team.Player ? GameController.instance.playerCommand
            : GameController.instance.enemyCommand;
        switch (usedCommand)
        {
            case Command.Garrison:
                // move to an x-position beyond the left end of the map and stay there
                Vector3 garrisonPos = new Vector3(garrisonXPos, transform.position.y, transform.position.z);
                MoveToTarget(garrisonPos);
                if (transform.position == garrisonPos && !inGarrison)
                {
                    GameController.instance.IncreaseGarrison(team);
                    inGarrison = true;
                }
                break;
            default:
                GameController.instance.ClearGarrison(team);
                inGarrison = false;
                if (collectorUnit.currentBag >= collectorUnit.bagCapacity)
                {
                    // Full bag: Move to base to deposit energy
                    if (!isAttacking) MoveToDepositPosition();
                }
                else
                {
                    // Not full: Find and mine the nearest energy source
                    if (target == null || !target.GetComponent<EnergySource>().IsAvailable()) FindNearestEnergySource();
                    else
                    {
                        if (Mathf.Abs(transform.position.x - target.position.x) < 0.8f
                            && Mathf.Abs(transform.position.y - target.position.y) < 0.1f)
                        {
                            HandleAttack(); // Perform the last attack that is not on cooldown
                        }
                        else
                        {
                            MoveToTarget(target);
                        }
                    }
                }
                break;
        }
    }

    public override void RegisterForRows() { } // must include to prevent being registered for defensive rows
    public override void UnregisterForRows() { }

    private void MoveToDepositPosition()
    {
        // Move towards the deposit position
        Vector3 targetPosition = new Vector3(collectorUnit.depositXPos, transform.position.y, transform.position.z);
        MoveToTarget(targetPosition);
    }

    private void FindNearestEnergySource()
    {
        // Find the nearest energy source
        EnergySource[] allEnergySources = FindObjectsByType<EnergySource>(FindObjectsSortMode.None);
        EnergySource nearestEnergySource = null;
        float nearestDistance = Mathf.Infinity;

        foreach (EnergySource energySource in allEnergySources)
        {
            if (energySource != null && energySource.IsAvailable())
            {
                float distance = Vector2.Distance(transform.position, energySource.transform.position);
                if (distance < nearestDistance)
                {
                    nearestEnergySource = energySource;
                    nearestDistance = distance;
                }
            }
        }

        if (nearestEnergySource != null)
        {
            target = nearestEnergySource.transform;
            RowManager.instance.UpdateFurthestX(team, target.position.x);
        }
    }
}
