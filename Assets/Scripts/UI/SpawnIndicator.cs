using UnityEngine;
using Unity.VectorGraphics;
using System.Collections.Generic;
using TMPro;

public class SpawnIndicator : MonoBehaviour
{
    static Queue<SpawnIndicator> trainingQueue = new Queue<SpawnIndicator>();   // First is currently training
    private SVGImage imageComponent; // Image component to fade
    private TextMeshProUGUI textComponent;   // Text component to update
    private SpawnButton spawnButton; // Reference to the SpawnButtonManager
    private float fadeOutDuration; // Duration for the fade-out effect

    public static void ClearQueue()
    {
        if (trainingQueue.Count != 0) trainingQueue.Clear();
    }

    public void Initialize(float fadeDuration, SpawnButton sb)
    {
        imageComponent = GetComponentInChildren<SVGImage>();
        textComponent = GetComponentInChildren<TextMeshProUGUI>();
        spawnButton = sb;
        fadeOutDuration = fadeDuration;

        // Set the initial text value to 1
        textComponent.text = "1";

        // Start the fade-out coroutine
        if (trainingQueue.Count == 0)
        {
            trainingQueue.Enqueue(this);
            StartFadeOut();
        }
        else
            trainingQueue.Enqueue(this);
    }

    public void IncrementText()
    {
        // Increment the number in the text component
        int currentNumber = int.Parse(textComponent.text);
        currentNumber++;
        textComponent.text = currentNumber.ToString();
        trainingQueue.Enqueue(this);
    }

    public void StartFadeOut()
    {
        StartCoroutine(FadeOutAndSpawn());
    }

    private System.Collections.IEnumerator FadeOutAndSpawn()
    {
        // Convert image color to include alpha fade
        Color imageColor = imageComponent.color;
        float fadeSpeed = 1f / fadeOutDuration;

        while (imageComponent.color.a > 0)
        {
            imageColor.a -= Time.deltaTime * fadeSpeed;
            imageComponent.color = imageColor;
            yield return null;
        }
        
        // Once faded out, decrement the text number
        int currentNumber = int.Parse(textComponent.text);
        currentNumber--;

        // Call GameController's SpawnUnit
        spawnButton.SpawnUnit();

        // Train the next in queue if there is one
        trainingQueue.Dequeue();
        if (trainingQueue.Count > 0)
        {
            SpawnIndicator nextTrained = trainingQueue.Peek();
            if (nextTrained != this) nextTrained.StartFadeOut();
        }

        if (currentNumber > 0)
        {
            // Reset alpha and update the number
            imageColor.a = 1f;
            imageComponent.color = imageColor;
            textComponent.text = currentNumber.ToString();

            // The queue is never empty at this point
            SpawnIndicator nextTrained = trainingQueue.Peek();
            if (nextTrained == this) nextTrained.StartFadeOut();    // we need to finish this coroutine before calling again
        }
        else
        {
            // Notify the manager and destroy the element
            spawnButton.NotifyElementDestroyed();
            Destroy(gameObject);
        }
    }
}
