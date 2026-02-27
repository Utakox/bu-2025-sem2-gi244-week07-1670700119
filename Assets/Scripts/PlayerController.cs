
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Event invoked once when the player triggers game over.
    public static event Action OnGameOver;

    public float jumpForce = 10f;
    public float gravityMultiplier = 1f;

    public bool isGameOver = false;
    private Rigidbody rb;
    private InputAction jumpAction;

    private bool isOnGround = false;
    void Awake()
    {
        isGameOver = false;
        rb = GetComponent<Rigidbody>();
        jumpAction = InputSystem.actions.FindAction("Jump");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Physics.gravity *= gravityMultiplier;
    }

    // Update is called once per frame
    void Update()
    {
        if (jumpAction.triggered && isOnGround == true && isGameOver == false)
        {
            rb.AddForce(jumpForce * Vector3.up, ForceMode.Impulse);
            isOnGround = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // if (collision.gameObject.tag == "Ground")
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
        }

        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Game Over");
            isGameOver = true;
    
            OnGameOver?.Invoke();
            //Time.timeScale = 0f;
        }
        
        
    }
}
