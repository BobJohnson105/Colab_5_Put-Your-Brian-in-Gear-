using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]
public class PhysicalButton : MonoBehaviour
{
    [Header("Per-button settings (edit on each instance)")]
    public float pressDepth = 0.05f;     // max distance it can travel down (world units)
    public float springStrength = 100f;  // how hard it pushes back up
    public float damping = 10f;          // stops it bouncing

    [Header("Events")]
    public UnityEvent onPressed;
    public UnityEvent onReleased;

    private Rigidbody rb;
    private Vector3 restPosition;
    private bool isDown;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        restPosition = transform.position;
        Debug.Log($"[{name}] Button ready", this);
    }

    void FixedUpdate()
    {
        Vector3 down = Vector3.down;

        // How far down are we? (0 = rest, pressDepth = fully down)
        float travel = Vector3.Dot(rb.position - restPosition, down);

        // Spring + damping pushing back up
        float speedAlongDown = Vector3.Dot(rb.GetPointVelocity(rb.position), down);
        float force = -(travel * springStrength) - (speedAlongDown * damping);
        rb.AddForce(down * force, ForceMode.Force);

        // Clamp: stay on the down line, between rest and pressDepth
        travel = Mathf.Clamp(travel, 0f, pressDepth);
        rb.position = restPosition + down * travel;

        // Events
        if (!isDown && travel >= pressDepth * 0.95f)
        {
            isDown = true;
            Debug.Log($"[{name}] PRESSED", this);
            onPressed.Invoke();
        }
        else if (isDown && travel <= pressDepth * 0.05f)
        {
            isDown = false;
            Debug.Log($"[{name}] RELEASED", this);
            onReleased.Invoke();
        }
    }
}