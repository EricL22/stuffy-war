using UnityEngine;
using UnityEngine.SceneManagement;

public class MapController : MonoBehaviour
{
    public Vector2[] levelPositions;
    public GameObject locationMarker;
    int currentLevel;
    public GameObject line;

    float speed = 100.0f;
    RectTransform markerTransform;
    Vector2 nextLevelPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (PlayerData.instance != null)
        {
            currentLevel = PlayerData.instance.currentLevel;
            PlayerData.instance.Save();
        }

        markerTransform = locationMarker.GetComponent<RectTransform>();
        if (currentLevel > 0 && currentLevel < levelPositions.Length)
            markerTransform.anchoredPosition = levelPositions[currentLevel - 1];
        nextLevelPos = levelPositions[currentLevel];

        for (int i = 0; i < currentLevel - 1; i++)
        {
            GameObject newLine = Instantiate(line, this.transform);
            newLine.SetActive(true);
            newLine.GetComponent<LineRendererUI>().CreateLine(levelPositions[i], levelPositions[i + 1]);
        }
    }

    // Update is called once per frame
    void Update()
    {
        float step = speed * Time.deltaTime;
        markerTransform.anchoredPosition = Vector2.MoveTowards(markerTransform.anchoredPosition, nextLevelPos, step);

        line.SetActive(true);
        line.GetComponent<LineRendererUI>().CreateLine(levelPositions[currentLevel - 1], markerTransform.anchoredPosition);

        if (markerTransform.anchoredPosition == nextLevelPos && Input.GetKeyDown(KeyCode.Space))
            SceneManager.LoadScene("Level");
    }
}
