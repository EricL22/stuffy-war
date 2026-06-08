using UnityEngine;

public class GuardUnitController : UnitController
{
    // Update is called once per frame
    void Update()
    {
        Command usedCommand = team == Team.Player ? GameController.instance.playerCommand
            : GameController.instance.enemyCommand;
        switch (usedCommand)
        {
            case Command.Garrison:
                // move to defending position and look for enemies
                if (target == null || target.GetComponent<IDamageable>().GetHealth() <= 0 || !TargetIsWithinXRangeOfAnyAttack())
                {
                    MoveToTarget(holdPos);
                    if (transform.position.x == holdPos.x)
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
                        MoveToTarget(new Vector3(holdPos.x, target.position.y));
                }
                break;
            default:
                // move to an x-position beyond the left end of the map and stay there
                Vector3 garrisonPos = new Vector3(garrisonXPos, holdPos.y);
                MoveToTarget(garrisonPos);
                if (transform.position == garrisonPos)
                {
                    UnregisterForRows();
                    Destroy(gameObject);
                }
                break;
        }
    }

    public override bool IsEnemy(Team otherTeam)
    {
        return false;
    }

    public override void RegisterForRows()
    {
        RowManager.instance.RegisterGuard(gameObject);
    }

    public override void UnregisterForRows()
    {
        RowManager.instance.UnregisterGuard(gameObject);
    }

    protected bool TargetIsWithinXRangeOfAnyAttack()
    {
        foreach (Attack a in unit.attacks)
        {
            if (Mathf.Abs(transform.position.x - target.position.x) < a.range)
                return true;
        }
        return false;
    }
}
