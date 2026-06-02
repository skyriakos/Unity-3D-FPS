using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    private CharacterController controller;
    public float speed = 5f;
    private Vector3 playerVelocity;

    private bool isGrounded;
    public float jumpPower = 1.5f;
    private float gravity = -9.8f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();    
    }

    void Update()
    {
        isGrounded = controller.isGrounded;
    }

    public void ProcessMove(Vector2 input)
    {
        Vector3 moveDirection = Vector3.zero;
        moveDirection.x = input.x;
        moveDirection.z = input.y;
        controller.Move(transform.TransformDirection(moveDirection) * speed * Time.deltaTime);
        
        // swsti efarmogi tis varititas
        playerVelocity.y += gravity * Time.deltaTime; // efarmozw varitita ston paixti
        if (isGrounded && playerVelocity.y < 0) 
        {
            playerVelocity.y = -2f;
        }
        controller.Move(playerVelocity * Time.deltaTime);
    }

    public void Jump() {
        if (isGrounded)
        {
            playerVelocity.y = Mathf.Sqrt(jumpPower * -3.0f * gravity);
        }
    }
}
