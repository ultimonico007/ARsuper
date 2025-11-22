using UnityEngine;

public class ForkliftController : MonoBehaviour
{
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    public float speed = 3000f;
    public float turnSpeed = 50f;

    private float moveInput;
    private float turnInput;

    public void ForwardDown() { moveInput = 1; }
    public void ForwardUp() { moveInput = 0; }

    public void BackDown() { moveInput = -1; }
    public void BackUp() { moveInput = 0; }

    public void TurnLeftDown() { turnInput = -1; }
    public void TurnLeftUp() { turnInput = 0; }

    public void TurnRightDown() { turnInput = 1; }
    public void TurnRightUp() { turnInput = 0; }

    private void FixedUpdate()
    {
        // Movimiento adelante/atrás
        rb.AddForce(transform.forward * moveInput * speed * Time.fixedDeltaTime);

        // Giro físico
        rb.AddTorque(transform.up * turnInput * turnSpeed * Time.fixedDeltaTime);
    }
}