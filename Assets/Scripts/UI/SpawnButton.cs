using UnityEngine;
using UnityEngine.UI;
using Unity.VectorGraphics;

public class SpawnButton : MonoBehaviour
{
    public GameObject indicatorPrefab; // Prefab of the element to spawn
    public GameObject unitPrefab;
    public Sprite lockedIcon;

    private GameObject activeElement; // The currently active element, if it exists
    private GameController gc;  // to make things more readable

    private void Start()
    {
        gc = GameController.instance;
        if (unitPrefab == null || PlayerData.instance.currentLevel < unitPrefab.GetComponent<Unit>().minLevel)
        {
            Destroy(GetComponent<Button>());
            Destroy(GetComponent<HoverOver>());
            GetComponent<SVGImage>().sprite = lockedIcon;
        }
    }

    public void OnButtonClick()
    {
        Unit unitUnit = unitPrefab.GetComponent<Unit>();
        int unitPop = unitUnit.popUsage;
        float trainingTime = unitUnit.trainingTime;
        int cost = unitUnit.cost;
        if (activeElement == null)
        {
            if (gc.playerPopulation + unitPop <= gc.popLimit && gc.playerEnergy >= cost)
            {
                // If no active element, instantiate a new one
                activeElement = Instantiate(indicatorPrefab, transform);

                // Initialize the element's logic
                SpawnIndicator spawnedElementScript = activeElement.GetComponent<SpawnIndicator>();
                spawnedElementScript.Initialize(trainingTime, this);
                gc.playerEnergy -= cost;
                gc.playerPopulation += unitPop;
            }
        }
        else
        {
            // If an active element exists, increment its text
            SpawnIndicator spawnedElementScript = activeElement.GetComponent<SpawnIndicator>();
            if (gc.playerPopulation + unitPop <= gc.popLimit && gc.playerEnergy >= cost)
            {
                spawnedElementScript.IncrementText();
                gc.playerEnergy -= cost;
                gc.playerPopulation += unitPop;
            }
        }
    }

    public void NotifyElementDestroyed()
    {
        // Reset the active element when it's destroyed
        activeElement = null;
    }

    public void SpawnUnit()
    {
        // Call GameController's SpawnUnit
        gc.SpawnUnit(unitPrefab, gc.playerSpawnPos, Team.Player);
    }
}
