using UnityEngine;
using UnityEngine.Events;

public class PhysicalButton : MonoBehaviour
{
    [Header("Button")]
    public Transform buttonTop;
    public float pressDepth = 0.05f;
    public float pressSpeed = 0.25f;   // units per second

    [Header("Detection (local to this object)")]
    public Vector3 detectionCenter = new Vector3(0f, 0.1f, 0f);
    public Vector3 detectionSize = new Vector3(0.5f, 0.2f, 0.5f);
    public LayerMask detectionLayers = ~0;   // everything by default

    [Header("Events")]
    public UnityEvent onPressed;
    public UnityEvent onReleased;

    private Vector3 startPosition;
    private bool eventFired;

    void Start()
    {
        startPosition = buttonTop.localPosition;
    }

    void FixedUpdate()
    {
        bool shouldBeDown = IsSomethingOnButton();

        Vector3 target = startPosition;
        if (shouldBeDown)
            target.y -= pressDepth;

        buttonTop.localPosition = Vector3.MoveTowards(
            buttonTop.localPosition,
            target,
            pressSpeed * Time.fixedDeltaTime
        );

        float currentDepth = startPosition.y - buttonTop.localPosition.y;

        if (shouldBeDown && !eventFired && currentDepth >= pressDepth - 0.001f)
        {
            eventFired = true;
            onPressed.Invoke();
        }
        else if (!shouldBeDown && eventFired && currentDepth <= 0.001f)
        {
            eventFired = false;
            onReleased.Invoke();
        }
    }

    bool IsSomethingOnButton()
    {
        Collider[] hits = Physics.OverlapBox(
            transform.TransformPoint(detectionCenter),
            detectionSize * 0.5f,
            transform.rotation,
            detectionLayers,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider hit in hits)
        {
            // Ignore the button's own colliders (base and top)
            if (hit.transform.IsChildOf(transform) || hit.transform == transform)
                continue;
            return true;
        }
        return false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(detectionCenter, detectionSize);
    }
}