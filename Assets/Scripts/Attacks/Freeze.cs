using UnityEngine;

public class Freeze : MonoBehaviour, IProjectile
{
    public Team team { get; set; }
    public float damage { get; set; }   // reuse this variable for freezeTime
    public float trueYPos { get; set; }
    public float range { get; set; }

    Unit target;
    private float timer = 0f;    // Timer to track time elapsed

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Get all colliders within detection range
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, range);

        // Initialize variables for closest enemy
        float closestDistance = Mathf.Infinity;

        // Check each collider
        foreach (Collider2D collider in colliders)
        {
            // Skip colliders belonging to this GameObject or its children
            if (collider.gameObject == this.gameObject)
                continue;

            UnitController unitController = collider.GetComponentInParent<UnitController>();
            Unit unit = collider.GetComponentInParent<Unit>();

            if (unitController != null && unit != null && unitController.IsEnemy(team) && unit.frozenSprite != null
                && !unit.isFrozen)
            {
                // Calculate distance to the enemy unit
                float distance = Vector2.Distance(transform.position, collider.transform.parent.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    target = unit;
                }
            }
        }

        if (target == null)
            Destroy(gameObject);
        else
            target.Freeze();
    }

    // Update is called once per frame
    void Update()
    {
        // Increment timer by the time elapsed since the last frame
        timer += Time.deltaTime;

        // Destroy after a set lifetime
        if (timer >= damage)
        {
            target.Unfreeze();
            Destroy(gameObject);
        }
    }
}
