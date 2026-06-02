using UnityEngine;

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput; // ta koumpia pou exw ruthmisei
    public PlayerInput.OnFootActions onFoot; // sugkekrimena gia to OnFoot action map pou exw ews twra
    private PlayerMovement pmove;
    private PlayerLook plook;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerInput = new PlayerInput();
        onFoot = playerInput.OnFoot;
        pmove = GetComponent<PlayerMovement>();
        plook = GetComponent<PlayerLook>();

        onFoot.Jump.performed += ctx => pmove.Jump();
    }

    private void Update()
    {
        pmove.ProcessMove(onFoot.Move.ReadValue<Vector2>());
        plook.ProcessLook(onFoot.Look.ReadValue<Vector2>());
    }
    private void OnEnable()
    {
        onFoot.Enable();
    }

    private void OnDisable()
    {
        onFoot.Disable();
    }
}
