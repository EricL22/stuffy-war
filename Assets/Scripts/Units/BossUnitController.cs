using UnityEngine;

public class BossUnitController : GiantUnitController
{
    Transform moveToTransform;
    public bool isEmerging;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    new void Start()
    {
        base.Start();
        GetComponentInChildren<Animator>().SetTrigger("Emerge");
        isEmerging = true;
        moveToTransform = GameObject.Find("EnemyStatue").transform;
        StartCoroutine(WaitToFinishEmerge());
    }

    // Update is called once per frame
    new void Update()
    {
        if (!isEmerging)
            base.Update();
    }

    protected System.Collections.IEnumerator WaitToFinishEmerge()
    {
        UnitAnimator ua = GetComponent<UnitAnimator>();

        if (ua != null)
        {
            ua.enabled = false;
            // Wait a tiny amount for the state to change
            yield return new WaitForSeconds(0.1f);

            // Get the current animation's length
            float animationLength = GetComponentInChildren<Animator>().GetCurrentAnimatorStateInfo(0).length;

            // Wait for the length of the animation to finish
            yield return new WaitForSeconds(animationLength);

            // Move off the statue's base (i.e. the bottom)
            while (transform.position != moveToTransform.position)
            {
                MoveToTarget(moveToTransform);
                yield return null;
            }

            // Once animation finishes, allow triggering it again
            isEmerging = false;
            ua.enabled = true;
        }
    }
}
