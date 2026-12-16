using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(GunController))]
public class Player : MonoBehaviour {
    [SerializeField] float moveSpeed = 5;

    Camera viewCamera;

    PlayerController controller;
    GunController gunController;

    InputAction moveAction;

    void Start () {
        controller = GetComponent<PlayerController>();
        gunController = GetComponent<GunController>();
        moveAction = InputSystem.actions.FindAction("Move");
        viewCamera = Camera.main;
    }
    void Update(){
        // Movement input
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 moveInput = new Vector3(input.x, 0, input.y);
        Vector3 moveVelocity = Vector3.ClampMagnitude(moveInput, 1) * moveSpeed;
        controller.Move(moveVelocity);

        // Look input
        Ray ray = viewCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane aimPlane = new Plane(Vector3.up, Vector3.up * gunController.GunHeight);

        float rayDistance;
        if(aimPlane.Raycast(ray, out rayDistance)) {
            Vector3 point = ray.GetPoint(rayDistance);
            // Debug.DrawLine(ray.origin,point,Color.red);
            controller.LookAt(point);
        }

        // Weapon input
        if(Mouse.current.leftButton.isPressed){
            gunController.Shoot();
        }

    }
}
