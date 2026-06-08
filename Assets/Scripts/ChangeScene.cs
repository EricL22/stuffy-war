using UnityEngine;

public class ChangeScene : MonoBehaviour
{
    public string[] sceneNames;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var children = GetComponentsInChildren<Transform>(true);

        // Deactivate all children first
        foreach (Transform child in children)
        {
            if (gameObject != child.gameObject)
                child.gameObject.SetActive(false);
        }

        // Search for the child by name
        foreach (Transform child in children)
        {
            if (child.name == sceneNames[PlayerData.instance.currentLevel - 1])
            {
                child.gameObject.SetActive(true);
                break;
            }
        }
    }
}
