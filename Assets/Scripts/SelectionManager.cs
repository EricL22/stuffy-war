using UnityEngine;
using UnityEngine.EventSystems;

public class SelectionManager : MonoBehaviour
{
    public static SelectionManager instance; // Singleton instance

    public PlayerController selectedUnit;    // Currently selected unit
    public PlayerController defaultUnit;     // Default unit when no unit is selected

    private void Awake()
    {
        // Ensure only one instance of the SelectionManager exists
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        /* Dynamically fetch the DefaultUnit on game start (only once for all PlayerControllers)
        if (defaultUnit == null)
        {
            defaultUnit = GameObject.Find("DefaultUnit").GetComponent<PlayerController>();
            if (defaultUnit == null)
                Debug.LogError("DefaultUnit GameObject not found! Ensure there's a GameObject named 'DefaultUnit' in the scene.");
            else
                SelectUnit(defaultUnit);
        }*/
        SelectDefault();
    }

    private void Update()
    {
        HandleSelection();

        if (selectedUnit != defaultUnit)
        {
            // The default unit follows the selected unit's x position
            defaultUnit.transform.position = new Vector3(selectedUnit.transform.position.x, defaultUnit.transform.position.y, defaultUnit.transform.position.z);
        }
    }

    void HandleSelection()
    {
        // Check for mouse click (left button)
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
        {
            // Convert mouse position to world point
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // Perform a 2D raycast at the mouse position
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

            if (hit.collider != null)
            {
                // Get the parent unit's PlayerController from the clicked child collider
                PlayerController clickedUnit = hit.collider.GetComponentInParent<PlayerController>();

                if (clickedUnit != null)
                {
                    // Handle selection or deselection
                    if (clickedUnit == selectedUnit)
                    {
                        // If this unit is already selected, deselect it and select the default unit
                        SelectDefault();
                    }
                    else
                    {
                        // Select the clicked unit and deselect the previously selected unit
                        SelectUnit(clickedUnit);
                    }
                }
            }
        }
    }

    void SelectUnit(PlayerController unit)
    {
        UnitController unitController = unit.GetComponent<UnitController>();

        // Deselect the previously selected unit
        if (selectedUnit != null)
        {
            DeselectUnit();
        }

        // Select this unit
        selectedUnit = unit;
        Camera.main.GetComponent<CameraFollow>().SetTarget(selectedUnit.transform);

        // Disable AI behavior in the UnitController
        if (unitController != null)
        {
            unitController.enabled = false;
        }

        Debug.Log($"{selectedUnit.name} is now selected.");
    }

    void DeselectUnit()
    {
        UnitController unitController = selectedUnit.GetComponent<UnitController>();

        // Re-enable AI behavior in the UnitController
        if (unitController != null)
        {
            unitController.enabled = true;
        }

        Debug.Log($"{selectedUnit.name} is now deselected.");
    }

    public void SelectDefault()
    {
        SelectUnit(defaultUnit);
    }
}
