using System.Diagnostics.Contracts;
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

    [ContextMenu("Play idle")] 
    public void isIdle()
    {
        animator.SetTrigger("isIdle");
    }

    [ContextMenu("Play sitting")]
    public void isSitting()
    {
        animator.SetTrigger("isSitting");
    }

    [ContextMenu("Is at desk")]
    public void isAtDesk()
    {
        animator.SetTrigger("isAtDesk");
    }
}