using UnityEngine;
using System;

public class ScalableObject : MonoBehaviour
{
    // Event triggered when the y-position changes
    public static event Action<GameObject> OnYPositionChanged;

    private float lastYPosition;

    void Start()
    {
        lastYPosition = transform.position.y;
    }

    void Update()
    {
        // Check if the y-position has changed
        if (Mathf.Abs(transform.position.y - lastYPosition) > Mathf.Epsilon)
        {
            lastYPosition = transform.position.y;

            // Notify listeners (e.g., ScalingManager) about the position change
            OnYPositionChanged?.Invoke(gameObject);
        }
    }
}
