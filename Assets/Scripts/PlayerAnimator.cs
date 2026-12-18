using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;  
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private float speedSmoothTime = 0.1f;

    private void OnEnable()
    {
        // TODO
        //movement.JumpStarted += OnJumpStarted();
    }

    private void OnDisable()
    {
		// TODO
		//movement.JumpStarted -= OnJumpStarted();
	}

	private void Update()
    {
		// TODO
		animator.SetFloat("Speed", movement.CurrentSpeed, speedSmoothTime, Time.deltaTime);
		animator.SetFloat("VerticalVecolity", movement.VerticalVelocity);
		animator.SetBool("IsCrouching", movement.IsCrouching);
		animator.SetBool("IsGrounded", movement.IsGrounded);
	}

    private void OnJumpStarted()
    {
        // TODO
        animator.SetTrigger("Jump");
    }
}
