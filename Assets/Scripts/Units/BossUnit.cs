using UnityEngine;
using UnityEngine.UI;

public class BossUnit : GiantUnit
{
    BossUnitController buc;
    Image fadeOverlay;
    GameScreen gameOverMenu;
    float fadeDuration = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        buc = uc as BossUnitController;

        GameObject[] allObjects = GameObject.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (GameObject obj in allObjects)
        {
            if (obj.name == "FadeOverlay")
                fadeOverlay = obj.GetComponent<Image>();
            if (obj.name == "GameScreen")
                gameOverMenu = obj.GetComponent<GameScreen>();
        }
    }

    public override void TakeDamage(float damage)
    {
        if (!buc.isEmerging)
            base.TakeDamage(damage);
    }

    protected override void Die()
    {
        base.Die();

        StartCoroutine(HandleGameOver());
    }

    protected override void PlayDeathSound() { }

    // Coroutine to fade to black and display the game-over menu
    private System.Collections.IEnumerator HandleGameOver()
    {
        UnitAnimator ua = GetComponent<UnitAnimator>();

        if (ua != null)
        {
            // Wait a tiny amount for the state to change
            yield return new WaitForSeconds(0.1f);

            // Get the current animation's length
            float animationLength = ua.GetAnimatorState().length;

            // Wait for the length of the animation to finish
            yield return new WaitForSeconds(animationLength);
        }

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
        gameOverMenu.DisplayWin();
        gameOverMenu.gameObject.SetActive(true);

        Time.timeScale = 0f;
        PlayerData.instance.currentLevel++; // so that the endgame check runs properly
    }
}
