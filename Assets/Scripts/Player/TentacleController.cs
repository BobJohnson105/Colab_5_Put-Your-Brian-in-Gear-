using System.Collections;
using UnityEngine;

public class TentacleController : MonoBehaviour
{



    public int axis;
    public ConstantForce extremityConstForce;
    public Transform tentacleEndTransform;
    public BrainManager brainManager;
    public InputReceiver currentInputReciever;
    public int playerNumber;

    private float xValue;
    private float zyValue;
    public float depthChoiceValue;
    public float grabValue;
    public float possessValue;

    public bool isLatched;
    public bool canLatch;

    public float speed;

    private void Start()
    {
        
    }

    public void ReadInputValues(float x, float zy, float depth, float grab, float possess)
    {
        xValue = x;
        zyValue = zy;
        depthChoiceValue = depth;
        grabValue = grab;
        possessValue = possess;
    }

    public void TryPossessBrainSection()
    {
        RaycastHit hit;

        if (Physics.Raycast(tentacleEndTransform.position, -transform.forward, out hit, 50))
        {
            Debug.Log(hit.collider.gameObject);

           
            if (hit.collider.TryGetComponent(out BrainSection brainSection))
            {
                brainManager.ToggleSelection(brainSection.brainPartName);

                currentInputReciever = brainSection.partReciever;

                isLatched = !isLatched;

                Rigidbody rb = GetComponent<Rigidbody>();

                rb.isKinematic = !GetComponent<Rigidbody>().isKinematic;

                if (rb.constraints == RigidbodyConstraints.None)
                {
                    rb.constraints = RigidbodyConstraints.FreezeAll;
                    rb.linearDamping = 100000;
                    //rb.angularDamping = 100000;
                }
                else
                {
                    rb.constraints = RigidbodyConstraints.FreezeRotation;
                    rb.linearDamping = 0;
                    //rb.angularDamping = 0;
                }
                

                Debug.Log(brainSection.partReciever);
            }
            
            
          
        }
    }

    private void Update()
    {
        if (!isLatched)
        {
            if (depthChoiceValue == 1)
            {
                extremityConstForce.force = new Vector3(xValue * speed, 0, zyValue * speed);
            }
            else
            {
                //extremityConstForce.force = new Vector3(xValue * 5, zyValue * 5, 0);
                extremityConstForce.force = new Vector3(xValue * speed, 0, zyValue * speed);
            }
        }
        else
        {
            currentInputReciever.ReadInputValues(xValue, zyValue, depthChoiceValue, grabValue);
        }
        

        if (possessValue == 1 && canLatch)
        {
            TryPossessBrainSection();

            StartCoroutine(LatchCooldown());
        }
    }

    private IEnumerator LatchCooldown()
    {
        canLatch = false;

        yield return new WaitForSeconds(1);

        canLatch = true;
    }
            
    
}
