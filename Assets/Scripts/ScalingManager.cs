using UnityEngine;

public class ScalingManager : MonoBehaviour
{
    [Header("Y Position Bounds")]
    public float lowerY = -5f;
    public float upperY = -2.65f;

    [Header("Scaling Factors")]
    public float lowerScale = 1.2f;
    public float upperScale = 0.8f;

    private void Start()
    {
        // Find all objects with the specified tag
        var objectsToScale = GameObject.FindObjectsByType<ScalableObject>(FindObjectsSortMode.None);

        // Apply scaling logic to all objects at Start
        foreach (ScalableObject obj in objectsToScale)
        {
            ScaleObject(obj.gameObject);
        }
    }

    void OnEnable()
    {
        // Subscribe to the position change event
        ScalableObject.OnYPositionChanged += ScaleObject;
    }

    void OnDisable()
    {
        // Unsubscribe to avoid memory leaks
        ScalableObject.OnYPositionChanged -= ScaleObject;
    }

    private void ScaleObject(GameObject obj)
    {
        // Get the object's current y position
        float currentY = obj.transform.position.y;

        // Clamp the y position between lowerY and upperY
        float clampedY = Mathf.Clamp(currentY, lowerY, upperY);

        // Calculate the interpolation factor (t) between 0 and 1
        float t = (clampedY - lowerY) / (upperY - lowerY);

        // Linearly interpolate the scale factor based on t
        float interpolatedScale = Mathf.Lerp(lowerScale, upperScale, t);

        // Apply the scale to the object uniformly
        obj.transform.localScale = new Vector3(interpolatedScale, interpolatedScale, interpolatedScale);
    }
}
