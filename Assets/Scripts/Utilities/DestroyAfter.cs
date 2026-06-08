using UnityEngine;

public class DestroyAfter : MonoBehaviour
{
    public float lifetime = 1f;
    private float timer = 0f;    // Timer to track time elapsed

    // Update is called once per frame
    void Update()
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
