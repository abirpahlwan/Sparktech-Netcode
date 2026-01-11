using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;

public class PlayerController : NetworkBehaviour
{
    float speed = 5f;
    float moveInput;

    private Animator animator;
    
    private Key punchKey = Key.P;
    private Key kickKey = Key.K;

    public override void OnNetworkSpawn()
    {
        
    }

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if(!IsOwner) return;

        moveInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.forward * moveInput * speed * Time.deltaTime);

        if (Keyboard.current[punchKey].wasPressedThisFrame)
        {
            animator.SetTrigger("Punch");
        }
        
        if (Keyboard.current[kickKey].wasPressedThisFrame)
        {
            animator.SetTrigger("Kick");
        }
    }
}
