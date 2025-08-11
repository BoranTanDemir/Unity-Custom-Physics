using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerVelocity))]
public class HandleAnimations : MonoBehaviour
{

    private PlayerVelocity playerVelocity;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        playerVelocity = GetComponent<PlayerVelocity>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerVelocity.GetDirectionalInput().x != 0)
        {
            if (playerVelocity.GetDirectionalInput().x == -1)
            {
                spriteRenderer.flipX = true;
            }
            else if (playerVelocity.GetDirectionalInput().x == 1)
            {
                spriteRenderer.flipX = false;
            }
        }
        if(playerVelocity.GetMovement().collisionDirection.below)
        {
            animator.SetBool("IsRunning", playerVelocity.GetDirectionalInput().x != 0);
        }
        else
        {
            animator.SetBool("IsRunning", false);
        }
    }
}
