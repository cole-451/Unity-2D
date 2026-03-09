using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShip2D : Ship2D
{
    private Vector2 inputMove = Vector2.zero;
    private PlayerInputSystem_Actions inputActions;

    private void Awake()
    {
        inputActions = new PlayerInputSystem_Actions();
    }

    void OnEnable()
    {
        inputActions.Enable();

        inputActions.Player.Move.performed += OnMove;
        inputActions.Player.Move.canceled += OnMove;

        inputActions.Player.Attack.performed += OnFire;
    }

    void OnDisable()
    {
        inputActions.Player.Move.performed -= OnMove;
        inputActions.Player.Move.canceled -= OnMove;

        inputActions.Player.Attack.performed -= OnFire;

        inputActions.Disable();
    }

    void Update()
    {
        Vector2 direction = inputMove * speed * Time.deltaTime;
        transform.Translate(direction, Space.World);
    }

    void OnMove(InputAction.CallbackContext ctx)
    {
        inputMove = ctx.ReadValue<Vector2>();
    }

    void OnFire(InputAction.CallbackContext ctx)
    {
        Instantiate(missilePrefab, emission.position, transform.rotation);
    }
}
