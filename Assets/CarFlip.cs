using UnityEngine;

public class CarFlip : MonoBehaviour
{
    public float flipForce = 300f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Press R to flip the car
        if (Input.GetKeyDown(KeyCode.R))
        {
            FlipCar();
        }
    }

    void FlipCar()
    {
        // Stop current movement
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Rotate car upright
        transform.rotation = Quaternion.Euler(0, transform.eulerAngles.y, 0);

        // Small upward force so it doesn't stick to ground
        rb.AddForce(Vector3.up * flipForce);
    }
}
