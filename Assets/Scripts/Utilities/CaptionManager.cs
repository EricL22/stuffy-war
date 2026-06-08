using UnityEngine;
using TMPro;

public class CaptionManager : MonoBehaviour
{
    public TextMeshProUGUI captionText;
    public string[] captions;
    int currentIndex;

    public void ShowCaption()
    {
        if (currentIndex >= 0 && currentIndex < captions.Length)
        {
            captionText.text = captions[currentIndex];
        }
    }

    public void NextIndex()
    {
        currentIndex++;
    }
}
