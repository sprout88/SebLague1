using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent (typeof (PlayerController))]
public class Player: MonoBehaviour
{
    public float moveSpeed = 5;
    PlayerController controller;
    InputAction moveAction;

    void Start () {
        controller = GetComponent<PlayerController>();
        moveAction = InputSystem.actions.FindAction("Move");
    }
    void Update(){
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 moveInput = new Vector3(input.x, 0, input.y);
        Vector3 moveVelocity = moveInput.normalized * moveSpeed;
        controller.Move(moveVelocity);
    }
}
