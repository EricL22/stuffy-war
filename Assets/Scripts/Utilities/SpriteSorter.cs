using UnityEngine;
using System.Collections.Generic;

public class SpriteSorter : MonoBehaviour
{
    public float sortingPrecision = 100f; // Precision for sorting
    public string targetSortingLayer = "Default"; // Target sorting layer to manage

    private HashSet<SpriteRenderer> spriteRenderers = new HashSet<SpriteRenderer>();

    private void Start()
    {
        // Initial registration of all existing SpriteRenderers
        RegisterAllSprites();
    }

    private void Update()
    {
        // Continuously update sorting orders for all relevant sprites
        foreach (var sr in spriteRenderers)
        {
            if (sr != null) // Ensure sprite still exists
                UpdateSortingOrder(sr);
        }
    }

    private void RegisterAllSprites()
    {
        // Find all SpriteRenderers in the scene
        SpriteRenderer[] allSprites = FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);

        foreach (var sr in allSprites)
        {
            if (IsValidSprite(sr))
            {
                spriteRenderers.Add(sr); // Add valid sprites to the set
            }
        }
    }

    private bool IsValidSprite(SpriteRenderer sr)
    {
        // Check if the sprite is on the target sorting layer
        return sr.sortingLayerName == targetSortingLayer && !spriteRenderers.Contains(sr);
    }

    private void UpdateSortingOrder(SpriteRenderer spriteRenderer)
    {
        // Calculate sorting order based on y-position
        spriteRenderer.sortingOrder = Mathf.RoundToInt(-spriteRenderer.transform.parent.position.y * sortingPrecision);

        /*var checkEnergySource = spriteRenderer.transform.parent.GetComponent<EnergySource>();
        if (checkEnergySource != null && spriteRenderer == checkEnergySource.depletionState)
            spriteRenderer.sortingOrder++;*/
    }

    private void LateUpdate()
    {
        // Continuously check for new sprites in the scene
        FindAndRegisterNewSprites();
    }

    private void FindAndRegisterNewSprites()
    {
        // Detect new sprites dynamically
        SpriteRenderer[] allSprites = FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);

        foreach (var sr in allSprites)
        {
            if (IsValidSprite(sr))
            {
                spriteRenderers.Add(sr);
            }
        }

        // Optionally, clean up destroyed or invalid sprites
        CleanUpDestroyedSprites();
    }

    private void CleanUpDestroyedSprites()
    {
        spriteRenderers.RemoveWhere(sr => sr == null || sr.sortingLayerName != targetSortingLayer);
    }
}
