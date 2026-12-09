using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    public float followSpeed = 5f;

    public Transform target;

    public float yOffset = .5f;

    // Update is called once per frame
    void Update()
    {

        Vector3 newPos = new Vector3(target.position.x, target.position.y + yOffset, -10f);
        transform.position = Vector3.Slerp(transform.position, newPos, followSpeed * Time.deltaTime);
        transform.position = new Vector3(target.position.x, Mathf.Clamp(target.position.y, -.9f, 10000), -10f);
        
    }
}
