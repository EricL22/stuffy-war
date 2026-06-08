using UnityEngine;
using UnityEngine.UI;

public interface ITargetable
{
    bool IsEnemy(Team otherTeam);
}

public interface IDamageable
{
    void TakeDamage(float damage);
    float GetHealth();
}

public abstract class Statue : MonoBehaviour, ITargetable, IDamageable
{
    public float health = 200f;

    protected float healthScaleFactor = 1f;

    public HealthBar healthBar;
    public Image fadeOverlay;
    public GameScreen gameOverMenu;
    float fadeDuration = 1f;
    bool isDead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
    {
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

    public abstract bool IsEnemy(Team otherTeam);
    public float GetHealth() { return health; }
    public virtual void TakeDamage(float damage)
    {
        health -= damage;
        healthBar.SetHealth(health);
        //Debug.Log($"{gameObject.name} took {damage} damage. Remaining health: {health}");

        if (health <= 0)
        {
            if (!isDead)
            {
                isDead = true;
                OnHealthDepleted();
            }
            else Debug.Log($"{gameObject.name} detecting extraneous collisions!");
        }
    }

    // Method to define end game behavior
    protected virtual void OnHealthDepleted()
    {
        StartCoroutine(HandleGameOver());
    }

    // Coroutine to fade to black and display the game-over menu
    private System.Collections.IEnumerator HandleGameOver()
    {
        fadeOverlay.gameObject.SetActive(true);
        float elapsedTime = 0f;
        Color initialColor = fadeOverlay.color;
        Color targetColor = new Color(0, 0, 0, 1); // Fully black overlay

        // Gradually increase the alpha of the fade overlay
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            fadeOverlay.color = Color.Lerp(initialColor, targetColor, elapsedTime / fadeDuration);
            yield return null;
        }

        // Ensure it is fully black
        fadeOverlay.color = targetColor;

        // Activate the Game Over menu
        gameOverMenu.gameObject.SetActive(true);

        Time.timeScale = 0f;
    }
}
