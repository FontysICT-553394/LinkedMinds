using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementScript : NetworkBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Rigidbody2D rigidBody2D;
    [SerializeField] private float moveSpeed = 5f;

    private Vector2 moveInput = Vector2.zero;
    private PlayerInput playerInput;

    private void Awake()
    {
        rigidBody2D = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
    }

    private void FixedUpdate()
    {
        if(!IsOwner) return;

        rigidBody2D.linearVelocity = new Vector2(moveInput.x * moveSpeed, rigidBody2D.linearVelocity.y);
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            playerCamera.enabled = false;
            
            if (playerInput != null)
                playerInput.enabled = false;
        }
    }
}