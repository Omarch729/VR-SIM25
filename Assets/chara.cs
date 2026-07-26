using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class XRPlayerMovement : MonoBehaviour
{
    [Header("Input Actions")]
    public InputActionProperty moveAction;

    [Header("Movement Settings")]
    public float moveSpeed = 1.5f;
    public Transform headTransform; // Usually the Main Camera in the XR Origin

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector2 input = moveAction.action.ReadValue<Vector2>();

        // Ignore small input values (to avoid drift)
        if (input.magnitude < 0.1f)
            return;

        Vector3 move = headTransform.forward * input.y + headTransform.right * input.x;
        move.y = 0; // Prevent movement in Y axis
        controller.Move(move * moveSpeed * Time.deltaTime);
    }
}
