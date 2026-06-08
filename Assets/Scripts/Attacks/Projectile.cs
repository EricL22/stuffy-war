using UnityEngine;

public interface IProjectile
{
    Team team { get; set; }
    float damage { get; set; }
    float trueYPos { get; set; }
    float range { get; set; }
}

public class Projectile : MonoBehaviour, IProjectile
{
    public Team team { get; set; }
    public float damage { get; set; }
    public float trueYPos { get; set; }
    public float range { get; set; }
    public GameObject impactEffect;
    public AudioClip destructSound;

    protected float speed = 10f;
    float destroyBound = 35f;
    private Vector3 startPosition;
    bool hit = false;

    private void Start()
    {
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);

        float traveledDistance = Vector3.Distance(startPosition, transform.position);

        if (transform.position.x > destroyBound || transform.position.x < -destroyBound || traveledDistance > range)
        {
            // Destroy the projectile if it crosses the X-axis bound
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        IDamageable detectedUnit = collision.transform.parent?.GetComponent<IDamageable>();
        ITargetable detectedTarget = collision.transform.parent?.GetComponent<ITargetable>();
        if (!hit && detectedUnit != null && detectedTarget != null
            && detectedTarget.IsEnemy(team)
            && Mathf.Abs(trueYPos - collision.transform.parent.position.y) <= 0.5f
            && detectedUnit.GetHealth() > 0)
        {
            hit = true;
            detectedUnit.TakeDamage(damage);
            HandleDestruction();
        }
    }

    protected void HandleDestruction()
    {
        AudioManager.instance.PlaySound(destructSound);
        if (impactEffect != null) Instantiate(impactEffect, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
