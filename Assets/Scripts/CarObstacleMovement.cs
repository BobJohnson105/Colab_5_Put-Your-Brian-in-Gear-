using UnityEngine;

public class CarObstacleMovement : MonoBehaviour
{
    private float speed;
    public float maxSpeed;
    public float minSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = Random.Range(maxSpeed, minSpeed);
    }

    // Update is called once per frame
    void Update()
    {
       
        transform.position = transform.position + new Vector3(0, 0, (-speed - PlayerManager.instance.speed) * Time.deltaTime);
    }
}
