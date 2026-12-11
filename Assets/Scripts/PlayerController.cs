
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float turnSpeed = 12f;

    private Rigidbody rb;
    private Vector3 movement;
    private Transform visualModel;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY |
                         RigidbodyConstraints.FreezeRotation;

        visualModel = transform.Find("HumanFigure");
    }

    void Update()
    {
        movement = Vector3.zero;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            movement.z += 1f;

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            movement.z -= 1f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            movement.x -= 1f;

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            movement.x += 1f;

        if (movement.sqrMagnitude > 0.001f)
        {
            movement.Normalize();
            if (visualModel != null)
            {
                Quaternion targetRot = Quaternion.LookRotation(movement, Vector3.up);
                visualModel.rotation = Quaternion.Slerp(visualModel.rotation, targetRot, turnSpeed * Time.deltaTime);
            }
        }
    }

    void FixedUpdate()
    {
        Vector3 newPosition = rb.position +
            movement * moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }
}
