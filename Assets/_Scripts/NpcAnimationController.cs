using UnityEngine;

public class NpcAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void isIdle()
    {
        animator.SetTrigger("isIdle");
    }

    public void isSitting()
    {
        animator.SetTrigger("isSitting");
    }

    public void isAtDesk()
    {
        animator.SetTrigger("isAtDesk");
    }

}
