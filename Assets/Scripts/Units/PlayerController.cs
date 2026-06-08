using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    public float leftBoundary = -23f;
    public float rightBoundary = 23f;
    public float bottomBoundary = -5f;
    public float topBoundary = -2.65f;

    private Unit unit;
    private bool isAttacking = false;
    float edgeSpeedMultiplier = 2f; // Multiplier for edge movement
    float edgeZoneFraction = 0.33f; // Fraction of the screen for edge zones

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        unit = GetComponent<Unit>();
    }

    // Update is called once per frame
    void Update()
    {
        // Only apply movement if this unit is selected
        if (SelectionManager.instance.selectedUnit == this && !unit.isFrozen)
        {
            if (!isAttacking) HandleMovement();
            HandleAttack();
        }
    }

    void HandleMovement()
    {
        // Get horizontal and vertical input
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        if (SelectionManager.instance.selectedUnit == SelectionManager.instance.defaultUnit)
        {
            HandleMouseEdgeMovement(ref horizontalInput);
        }

        // Calculate movement based on input and speed
        Vector3 movement = new Vector3(horizontalInput * unit.moveSpeed * Time.deltaTime,
                                        verticalInput * unit.moveSpeed * Time.deltaTime, 0f);

        // Apply movement to the GameObject's position
        transform.position += movement;

        float clampedX = Mathf.Clamp(transform.position.x, leftBoundary, rightBoundary);
        float clampedY = Mathf.Clamp(transform.position.y, bottomBoundary, topBoundary);
        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }

    private void HandleMouseEdgeMovement(ref float hInput)
    {
        // If the mouse is over the UI, disable edge movement
        if (EventSystem.current.IsPointerOverGameObject()) return;

        // If there's keyboard input, prioritize that over mouse input
        if (Mathf.Abs(hInput) > Mathf.Epsilon) return;

        Vector3 mousePosition = Input.mousePosition;
        float screenWidth = Screen.width;

        // Define screen zones for edge movement
        float leftEdge = screenWidth * edgeZoneFraction;
        float rightEdge = screenWidth * (1f - edgeZoneFraction);

        if (mousePosition.x < leftEdge)
        {
            // Move left: speed increases the closer the mouse is to the edge
            float distanceToEdge = (leftEdge - mousePosition.x) / leftEdge;
            hInput = -(1f + edgeSpeedMultiplier * distanceToEdge);
        }
        else if (mousePosition.x > rightEdge)
        {
            // Move right: speed increases the closer the mouse is to the edge
            float distanceToEdge = (mousePosition.x - rightEdge) / (screenWidth - rightEdge);
            hInput = 1f + edgeSpeedMultiplier * distanceToEdge;
        }
    }

    void HandleAttack()
    {
        foreach (var attack in unit.attacks)
        {
            if (Input.GetKey(attack.attackKey) && !isAttacking) // Check if the correct attack key is pressed
            {
                Debug.Log(gameObject.name + " performed " + attack.name + " attack.");
                unit.PerformAttack(attack);
                isAttacking = true;
                StartCoroutine(WaitToFinishAttack());
            }
        }
    }

    private System.Collections.IEnumerator WaitToFinishAttack()
    {
        UnitAnimator ua = GetComponent<UnitAnimator>();

        if (ua != null)
        {
            // Wait a tiny amount for the state to change
            yield return new WaitForSeconds(0.1f);

            // Get the current animation's length
            float animationLength = ua.GetAnimatorState().length;

            // Wait for the length of the animation to finish
            yield return new WaitForSeconds(animationLength);

            // Once animation finishes, allow triggering it again
            isAttacking = false;
        }
    }
}
