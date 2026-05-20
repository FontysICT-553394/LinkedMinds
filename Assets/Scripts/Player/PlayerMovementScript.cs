using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementScript : NetworkBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private AudioListener audioListener;
    [SerializeField] private Rigidbody2D rigidBody2D;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float groundCheckDistance = 0.5f;
    [SerializeField] private List<LayerMask> groundLayer;

    private Vector2 moveInput = Vector2.zero;
    private PlayerInput playerInput;
    public bool jumpRequested = false;

    private void Awake()
    {
        rigidBody2D = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
    }

    private void FixedUpdate()
    {
        if (!IsOwner) 
            return;

        rigidBody2D.linearVelocity = new Vector2(moveInput.x * moveSpeed, rigidBody2D.linearVelocity.y);

        if (jumpRequested)
        {
            if (IsGrounded())
                rigidBody2D.linearVelocity = new Vector2(rigidBody2D.linearVelocity.x, jumpForce);
            
            jumpRequested = false;
        }
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnJump(InputValue value)
    {
        if (!IsOwner) 
            return;
        
        float v = value.Get<float>();
        if (v > 0.5f)
            jumpRequested = true;
    }

    private bool IsGrounded()
    {
        // start the ray slightly below the transform to avoid hitting the player's own collider
        Vector2 origin = (Vector2)transform.position + Vector2.down * 0.1f;
        float distance = groundCheckDistance;

        // build a combined layer mask from the serialized list (if empty, use everything)
        int layerMask = (groundLayer != null && groundLayer.Count > 0) ? 0 : ~0;
        if (groundLayer != null && groundLayer.Count > 0)
        {
            foreach (var lm in groundLayer)
                layerMask |= lm.value;
        }
        
        Debug.Log(origin + " with mask " + layerMask);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, distance, layerMask);
        Debug.DrawRay(origin, Vector2.down * distance, Color.red, 3f);
        Debug.Log(hit.collider);

        if (hit.collider != null && !hit.collider.isTrigger && hit.collider.gameObject != gameObject)
            return true;

        return false;
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            if (playerCamera != null)
                playerCamera.enabled = false;

            if (playerInput != null)
                playerInput.enabled = false;
            
            if(audioListener != null)
                audioListener.enabled = false;
        }
    }
}