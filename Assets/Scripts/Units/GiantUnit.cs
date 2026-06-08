using UnityEngine;

public class GiantUnit : Unit
{
    public HealthBar healthBar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        float oldHealth = health;
        base.Start();

        float healthScaleFactor = health / oldHealth;
        Transform childTransform = GetComponentInChildren<SpriteRenderer>().transform;

        // Get the child's current local position (relative to the parent).
        Vector3 childLocalPos = childTransform.localPosition;
        // 1. Adjust the child’s local position to the parent’s center.
        childTransform.localPosition =
            Vector3.Scale(childLocalPos, new Vector3(healthScaleFactor, healthScaleFactor, 1f));
        // 2. Apply the scaling factor.
        childTransform.localScale = new Vector3(childTransform.localScale.x * healthScaleFactor,
                                    childTransform.localScale.y * healthScaleFactor,
                                    childTransform.localScale.z);

        healthBar.SetMaxHealth(health);
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        healthBar.SetHealth(health);
    }

    protected override void Die()
    {
        Destroy(healthBar.transform.parent.gameObject);
        base.Die();
    }
}
