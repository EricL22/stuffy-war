using UnityEngine;

public class LineRendererUI : MonoBehaviour
{
    RectTransform m_myTransform;

    public void CreateLine(Vector2 point1, Vector2 point2)
    {
        m_myTransform = GetComponent<RectTransform>();

        Vector2 midpoint = (point1 + point2) / 2f;
        m_myTransform.anchoredPosition = midpoint;

        Vector2 dir = point1 - point2;
        m_myTransform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        m_myTransform.sizeDelta = new Vector2(1f, 1f);
        m_myTransform.localScale = new Vector3(dir.magnitude, 5f, 1f);
    }
}
