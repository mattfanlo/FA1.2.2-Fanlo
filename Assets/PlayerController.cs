using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    [Header("Rotate & Scale")]
    public float rotationSpeed = 90f; // degrees/sec (for X key)
    public float scaleSpeed = 0.8f;   // units/sec
    public float minScale = 0.3f;
    public float maxScale = 3f;

    private Rigidbody rb;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Movement (WASD)
        float h = 0f;
        float v = 0f;

        if (Input.GetKey(KeyCode.W)) v = 1f;
        if (Input.GetKey(KeyCode.S)) v = -1f;
        if (Input.GetKey(KeyCode.A)) h = -1f;
        if (Input.GetKey(KeyCode.D)) h = 1f;

        Vector3 moveDir = new Vector3(h, 0f, v).normalized;

        if (moveDir.magnitude > 0.1f)
        {
            // Move in that direction
            transform.Translate(moveDir * moveSpeed * Time.deltaTime, Space.World);

            // Rotate face towards movement
            Quaternion targetRotation = Quaternion.LookRotation(moveDir, Vector3.up) * Quaternion.Euler(0, 90, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
        }

        // Rotate with X (hold Shift to rotate the other way)
        if (Input.GetKey(KeyCode.X))
        {
            float dir = Input.GetKey(KeyCode.LeftShift) ? -1f : 1f;
            transform.Rotate(Vector3.up, dir * rotationSpeed * Time.deltaTime, Space.Self);
        }

        // Scale with Y (hold Shift to shrink)
        if (Input.GetKey(KeyCode.Y))
        {
            float dir = Input.GetKey(KeyCode.LeftShift) ? -1f : 1f;
            Vector3 newScale = transform.localScale + Vector3.one * dir * scaleSpeed * Time.deltaTime;

            newScale.x = Mathf.Clamp(newScale.x, minScale, maxScale);
            newScale.y = Mathf.Clamp(newScale.y, minScale, maxScale);
            newScale.z = Mathf.Clamp(newScale.z, minScale, maxScale);

            transform.localScale = newScale;
        }

        // Jump with Space
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    // Detect ground
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
