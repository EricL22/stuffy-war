using UnityEngine;

public class DeathFreezer : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Function called by the animation event
    public void FreezeOnLastFrame()
    {
        // Set the animator speed to 0 to stop the animation
        animator.speed = 0f;
    }
}
