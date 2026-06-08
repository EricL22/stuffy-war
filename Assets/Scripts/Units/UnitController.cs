using UnityEngine;

public enum Team
{
    Player,
    Enemy
}

public class UnitController : MonoBehaviour, ITargetable
{
    public Team team;
    protected Unit unit;
    protected Transform target;
    public Vector3 holdPos;
    protected bool isAttacking = false;
    protected float garrisonXPos;
    protected float detectionRange = 10f;
    public int rowIndex;

    private int nextAttack; // save the next attack index for use past the animation delay
    public bool inGarrison = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
    {
        unit = GetComponent<Unit>();
        garrisonXPos = GameController.instance.garrisonXPos;
        if (team == Team.Enemy)
        {
            garrisonXPos = -garrisonXPos;
        }

        // set detection range to the min of 10 and max weapon range
        foreach (Attack a in unit.attacks)
        {
            if (a.range > detectionRange) detectionRange = a.range;
        }

        nextAttack = unit.attacks.Length - 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (!unit.isFrozen && !isAttacking)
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
                case Command.Defend:
                    GameController.instance.ClearGarrison(team);
                    inGarrison = false;
                    // move just beyond the furthest miner and look for enemies
                    // if we are attacking a statue just cancel that attack
                    if (target == null || InvalidTarget(target))
                    {
                        target = null;
                        MoveToTarget(holdPos);
                        if (transform.position == holdPos) ResetRotation();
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
                    break;
                case Command.Attack:
                    GameController.instance.ClearGarrison(team);
                    inGarrison = false;
                    // move forward and look for enemies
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
                    break;
            }
        }
    }

    protected void ValidateTargetingRotation()
    {
        if (transform.position.x - target.position.x < 0) transform.rotation = Quaternion.identity;
        else transform.rotation = Quaternion.Euler(0f, 180f, 0f);
    }

    void ResetRotation()
    {
        switch (team)
        {
            case Team.Player:
                transform.rotation = Quaternion.identity;
                break;
            case Team.Enemy:
                transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                break;
        }
    }

    public virtual void RegisterForRows()
    {
        holdPos = RowManager.instance.RegisterUnitWithTarget(gameObject);
    }

    public virtual void UnregisterForRows()
    {
        RowManager.instance.UnregisterUnit(gameObject, rowIndex);
    }

    public virtual bool IsEnemy(Team otherTeam)
    {
        return this.team != otherTeam; // Returns true if the other unit is on a different team
    }

    protected void MoveToTarget(Vector3 targetPosition)
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, unit.moveSpeed * Time.deltaTime);
    }

    protected void MoveToTarget(Transform goal)
    {
        Vector3 targetPosition = new Vector3(goal.position.x, goal.position.y, transform.position.z);
        MoveToTarget(targetPosition);
    }

    protected virtual bool InvalidTarget(Transform target)
    {
        return target.GetComponent<IDamageable>().GetHealth() <= 0
            || target.GetComponent<UnitController>() != null && target.GetComponent<UnitController>().inGarrison
            || team == Team.Player && GameController.instance.playerCommand == Command.Defend
                    && target.position.x - RowManager.instance.playerRootX > 15
            || team == Team.Enemy && GameController.instance.enemyCommand == Command.Defend
                    && RowManager.instance.enemyRootX - target.position.x > 15;
    }

    protected void DetectEnemies()
    {
        // Get all colliders within detection range
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, detectionRange);

        // Initialize variables for closest enemy
        float closestDistance = Mathf.Infinity;

        // Check each collider
        foreach (Collider2D collider in colliders)
        {
            // Skip colliders belonging to this GameObject or its children
            if (collider.gameObject == this.gameObject)
                continue;

            ITargetable unitController = collider.GetComponentInParent<ITargetable>();

            if (unitController != null && unitController.IsEnemy(team) && !InvalidTarget(collider.transform.parent))
            {
                // Calculate distance to the enemy unit
                float distance = Vector2.Distance(transform.position, collider.transform.parent.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    target = collider.transform.parent;
                }
            }
        }
    }

    protected bool TargetIsWithinRangeOfAnyAttack()
    {
        foreach (Attack a in unit.attacks)
        {
            if (TargetIsWithinRangeOfAttack(a))
                return true;
        }
        return false;
    }

    // Call assuming target != null
    protected virtual bool TargetIsWithinRangeOfAttack(Attack a)
    {
        return Mathf.Abs(transform.position.x - target.position.x) < a.range && Mathf.Abs(transform.position.y - target.position.y) < 0.5f;
    }

    protected void HandleAttack()
    {
        if (nextAttack < 0) nextAttack = unit.attacks.Length - 1;

        Attack attack = unit.attacks[nextAttack];
        if (!TargetIsWithinRangeOfAttack(attack)) { nextAttack--; return; }
        if (isAttacking) return;
        
        unit.PerformAttack(attack);
        isAttacking = true;
        StartCoroutine(WaitToFinishAttack());
        nextAttack--;
    }

    protected System.Collections.IEnumerator WaitToFinishAttack()
    {
        UnitAnimator ua = GetComponent<UnitAnimator>();

        if (ua != null)
        {
            // Wait a tiny amount for the state to change
            yield return new WaitForSeconds(0.1f);

            // Get the current animation's length
            float animationLength = ua.GetAnimatorState().length + 0.4f;

            // Wait for the length of the animation to finish
            yield return new WaitForSeconds(animationLength);

            // Once animation finishes, allow triggering it again
            isAttacking = false;
        }
    }
}
