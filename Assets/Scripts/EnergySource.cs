using UnityEngine;

public class EnergySource : MonoBehaviour
{
    public int energyAmount = 5000; // Total energy available at this source
    int maxEnergyAmount;
    public bool isDepleted => energyAmount <= 0; // Check if the source is depleted

    public SpriteRenderer depletionState;

    private void Start()
    {
        maxEnergyAmount = energyAmount;
        UpdateDepletionVisual();
    }

    public int Mine(int requestAmount, int collectorCapacity)
    {
        if (isDepleted) return 0;

        int maxMinedAmount = Mathf.Min(requestAmount, energyAmount);
        int minedAmount = Mathf.Min(maxMinedAmount, collectorCapacity);

        energyAmount -= minedAmount;
        //Debug.Log($"Mined {minedAmount} energy. Remaining energy: {energyAmount}");

        UpdateDepletionVisual();

        if (isDepleted)
        {
            Debug.Log($"Energy source at {transform.position} is depleted.");
        }
        return minedAmount;
    }

    private void UpdateDepletionVisual()
    {
        if (depletionState == null) return;

        // Calculate the depletion ratio (0 = full, 1 = depleted)
        float depletionRatio = 1f - Mathf.Sqrt((float)energyAmount / maxEnergyAmount);

        // Set the brightness of the depletionState sprite based on depletionRatio
        depletionState.color = new Color(
            depletionRatio,
            depletionRatio,
            depletionRatio,
            depletionState.color.a
        );
    }

    public bool IsAvailable()
    {
        return !isDepleted;
    }
}
