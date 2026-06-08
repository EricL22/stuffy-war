using UnityEngine;

public class AOEProjectile : Projectile
{
    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);

        if (transform.position.y < trueYPos)
        {
            // Destroy the projectile if it hits the ground
            Explode();
        }
    }

    void Explode()
    {
        // Get all colliders within detection range
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, range);

        // Check each collider
        foreach (Collider2D collider in colliders)
        {
            // Skip colliders belonging to this GameObject or its children
            if (collider.gameObject == this.gameObject)
                continue;

            ITargetable unitController = collider.GetComponentInParent<ITargetable>();
            IDamageable detectedUnit = collider.GetComponentInParent<IDamageable>();

            if (unitController != null && detectedUnit != null && unitController.IsEnemy(team))
            {
                detectedUnit.TakeDamage(damage);
            }
        }

        HandleDestruction();
    }
}
