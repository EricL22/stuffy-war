using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.VectorGraphics;
using TMPro;

public class GameScreen : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI messageText;
    public TextMeshProUGUI unitText;
    public SVGImage backgroundImage;

    public string[] titles;
    public string[] startMessages;
    public string[] winMessages;
    public string[] unitMessages;
    public string[] lostMessages;
    public Sprite[] winBackgrounds;

    AudioSource audioSource;
    int levelIndex;
    bool hasWon;
    bool hasLost;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelIndex = PlayerData.instance.currentLevel - 1;
        
        titleText.text = titles[levelIndex];
        messageText.text = startMessages[levelIndex];

        audioSource = GameObject.Find("Audio Source").GetComponent<AudioSource>();
    }

    void Update()
    {
        // Check if the spacebar is pressed to start the game
        if (Time.timeScale == 0 && Input.GetKeyDown(KeyCode.Space))
        {
            Time.timeScale = 1f;
            gameObject.SetActive(false);

            if (!hasWon && !hasLost) audioSource.Play();
            if (hasWon || hasLost) SpawnIndicator.ClearQueue();
            if (hasWon)
            {
                if (PlayerData.instance.currentLevel < 13)
                    SceneManager.LoadScene("Upgrade");
                else
                {
                    PlayerData.instance.Save(); // to enable restarting the game after exiting
                    SceneManager.LoadScene("MainMenu");
                }
            }
            if (hasLost) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void DisplayWin()
    {
        messageText.text = winMessages[levelIndex];
        unitText.text = unitMessages[levelIndex];
        if (winBackgrounds[levelIndex] != null)
            backgroundImage.sprite = winBackgrounds[levelIndex];
        hasWon = true;
        audioSource.Stop();
    }

    public void DisplayLose()
    {
        messageText.text = lostMessages[levelIndex];
        hasLost = true;
        audioSource.Stop();
    }
}
