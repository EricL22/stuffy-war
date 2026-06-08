using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void GetScene(int index)
    {
        SceneManager.LoadScene(index);
    }

    public void StartGame()
    {
        if (PlayerData.instance.currentLevel > 12)
            PlayerData.instance.Clear();
        
        if (PlayerData.instance.currentLevel > 1)
            GetScene(2);
        else
            GetScene(1);
    }
}
