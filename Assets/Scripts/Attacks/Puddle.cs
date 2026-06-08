using UnityEngine;

public class Puddle : MonoBehaviour, IProjectile
{
    public Team team { get; set; }
    public float damage { get; set; }
    public float trueYPos { get; set; }
    public float range { get; set; }

    Vector3 targetPosition;
    private float speed = 10f;
    private float lifetime = 20f;
    private float timer = 0f;    // Timer to track time elapsed
    bool landed => transform.position == targetPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetPosition = transform.position + transform.right * range * Random.Range(0.1f, 1f);
        targetPosition.x = Mathf.Clamp(targetPosition.x, -35, 35);
        targetPosition.y = Mathf.Clamp(transform.position.y + Random.Range(-0.5f, 0.5f), -5f, -2.7f);
    }

    // Update is called once per frame
    void Update()
    {
        if (!landed)
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        else
        {
            // Increment timer by the time elapsed since the last frame
            timer += Time.deltaTime;

            // Destroy after a set lifetime
            if (timer >= lifetime)
            {
                Destroy(gameObject);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Unit detectedUnit = collision.transform.parent?.GetComponent<Unit>();
        ITargetable detectedTarget = collision.transform.parent?.GetComponent<ITargetable>();
        if (landed && detectedUnit != null && detectedTarget != null
            && detectedTarget.IsEnemy(team)
            && Mathf.Abs(transform.position.y - collision.transform.parent.position.y) <= 0.5f
            && detectedUnit.GetHealth() > 0)
        {
            detectedUnit.TakeDamage(damage);
            detectedUnit.moveSpeed *= 1f - damage * 0.1f;   // slowdown factor is damage * 10%
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Unit detectedUnit = collision.transform.parent?.GetComponent<Unit>();
        ITargetable detectedTarget = collision.transform.parent?.GetComponent<ITargetable>();
        if (landed && detectedUnit != null && detectedTarget != null
            && detectedTarget.IsEnemy(team)
            && Mathf.Abs(transform.position.y - collision.transform.parent.position.y) <= 0.5f
            && detectedUnit.GetHealth() > 0)
        {
            detectedUnit.moveSpeed *= 1f / (1f - damage * 0.1f);
        }
    }
}
