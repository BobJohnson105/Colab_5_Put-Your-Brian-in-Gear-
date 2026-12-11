using UnityEngine;
using static UnityEditor.ShaderData;

public class PlayerManager : MonoBehaviour
{
    //Player manager singleton to store key game variables and information

    public static PlayerManager instance { get; private set; }
    public float maxSpeed;
    public float speed;

    public Camera mainCam;
    public Transform carPivot;
    public Transform carChassis;

    public float yaw;
    public float yawSpeed;
    public float rotateSpeed;
    public float yRotate;

    public float maxAngleRotate;
    public Vector3 rotateTarget;
    private Vector3 camRotateTarget;

    public float howForwards;
    public Transform target;
    public Transform lookTarget;
    public float targetDistance;

    public SteeringWheel steeringWheel;
    public PedalController pedal;

    private void Awake()
    {
        //Check there is only one static reference in the scene
        if (instance != null && instance != this)
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }
    }

    private void Start()
    {
        target.position = carPivot.transform.position;
        target.position = target.position + new Vector3(0, 0, targetDistance);
    }

    private void Update()
    {
        //Debug.Log(pedal.pedalValue);
        speed = 10f + (maxSpeed * pedal.pedalValue);
        VectorDot();
        yaw = steeringWheel.steeringValue;
        yaw = Mathf.Clamp(yaw, -1, 1);
        target.localPosition = new Vector3(yaw * maxAngleRotate, target.localPosition.y, target.localPosition.z);
        lookTarget.localPosition = new Vector3(yaw * maxAngleRotate * 0.01f, lookTarget.localPosition.y, lookTarget.localPosition.z);
        rotateTarget = target.position - carPivot.transform.position;
        camRotateTarget = lookTarget.position - mainCam.transform.position;
        float singleStep = rotateSpeed * Time.deltaTime;
        //Vector3 newDirection = Vector3.RotateTowards(transform.forward, rotateTarget, singleStep, 0.0f);
        //Debug.DrawRay(transform.position, newDirection, Color.red);
        carPivot.transform.rotation = Quaternion.Slerp(carPivot.rotation, Quaternion.LookRotation(rotateTarget), singleStep);
        mainCam.transform.rotation = Quaternion.Slerp(mainCam.transform.rotation, Quaternion.LookRotation(camRotateTarget), singleStep);

        //yRotate = Mathf.Clamp(yRotate + (yaw * Time.deltaTime * rotateSpeed), -maxAngleRotate, maxAngleRotate);
        //carPivot.transform.rotation = Quaternion.Euler(0, yRotate, 0);
        carChassis.transform.position += new Vector3(yaw * yawSpeed, 0, 0) * Time.deltaTime;
    }

    public void VectorDot()
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);

        howForwards = speed * Vector3.Dot(forward, Vector3.forward);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            EventSystem.EventOver(false, 100f);
        }
    }

}
