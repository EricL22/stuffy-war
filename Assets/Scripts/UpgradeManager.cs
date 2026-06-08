using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UpgradeManager : MonoBehaviour
{
    public TextMeshProUGUI infoText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerData.instance.upgradePoints += 4;
    }

    // Update is called once per frame
    void Update()
    {
        infoText.text = "Upgrade Points: " + PlayerData.instance.upgradePoints.ToString();

        if (Input.GetKeyDown(KeyCode.Space))
            SceneManager.LoadScene("Map");
    }
}
