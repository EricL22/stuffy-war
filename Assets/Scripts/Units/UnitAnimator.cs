using UnityEngine;

public class UnitAnimator : MonoBehaviour
{
    private Animator animator;
    private Vector3 lastPosition; // Tracks previous position for movement detection

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = transform.position.x - lastPosition.x;
        lastPosition = transform.position;

        animator.SetFloat("Speed", Mathf.Abs(moveX) / Time.deltaTime);

        // Flip the transform based on the direction of movement (left or right)
        if (moveX < 0)
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        }
        else if (moveX > 0)
        {
            transform.rotation = Quaternion.identity;
        }
    }

    public void TriggerAnimation(string trigger)
    {
        animator.SetTrigger(trigger);
    }

    public AnimatorStateInfo GetAnimatorState()
    {
        return animator.GetCurrentAnimatorStateInfo(0);
    }

    public AnimatorControllerParameter[] GetAnimatorParameters()
    {
        return animator.parameters;
    }

    public void Disable() { animator.enabled = false; }
    public void Enable() { animator.enabled = true; }

    public Animator GetAnimator()
    {
        return animator;
    }
}
