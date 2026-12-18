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
        //RaycastHit hit; Physics.Raycast(tentacleEndTransform.position, -transform.forward, out hit, 50)

        Collider[] hit = Physics.OverlapSphere(tentacleEndTransform.position, 0.5f, 1 << 6);

        if (hit != null)
        {
            Debug.Log(hit[0].gameObject);

           
            if (hit[0].TryGetComponent(out BrainSection brainSection))
            {
                brainManager.ToggleSelection(brainSection.brainPartName);

                currentInputReciever = brainSection.partReciever;

                isLatched = !isLatched;

                Rigidbody rb = GetComponent<Rigidbody>();

                rb.isKinematic = !GetComponent<Rigidbody>().isKinematic;

                if (rb.constraints == RigidbodyConstraints.None)
                {
                    extremityConstForce.force = Vector3.zero;
                    rb.constraints = RigidbodyConstraints.FreezeAll;
                    rb.linearDamping = 999999;
                }
                else
                {
                    rb.constraints = RigidbodyConstraints.None;
                    rb.linearDamping = 1;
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
                extremityConstForce.force = new Vector3(xValue * 10, 0, zyValue * 10);
            }
            else
            {
                //extremityConstForce.force = new Vector3(xValue * 5, zyValue * 5, 0);
                extremityConstForce.force = new Vector3(xValue * 10, 0, zyValue * 10);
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

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(tentacleEndTransform.position, 0.5f);
    }


}
