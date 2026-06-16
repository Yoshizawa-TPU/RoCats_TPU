using UnityEngine;

public class WallHitTrigger : MonoBehaviour
{
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void HitWall()
    {
        animator.SetTrigger("HitWall");
    }
}
