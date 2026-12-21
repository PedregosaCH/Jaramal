using UnityEngine;

public class Netan : MonoBehaviour
{

    [Header("Motion Settings")]
    public float rotationSpeedXSelf = 0f; // Rotation speed in degrees per second
    public float rotationSpeedYSelf = 0f; // Rotation speed in degrees per second
    public float rotationSpeedZSelf = 0f; // Rotation speed in degrees per second

    public float rotationSpeedXWorld = 0f; // Rotation speed in degrees per second
    public float rotationSpeedYWorld = 0f; // Rotation speed in degrees per second
    public float rotationSpeedZWorld = 0f; // Rotation speed in degrees per second

    public float bobbingAmount = 0.1f; // Amplitude of bobbing motion
    public float bobbingSpeed = 1f; // Speed of bobbing motion

    
    private Vector3 startPosition;
    private float timer;

    void Start()
    {
        // Remember the original position of the GameObject
        //startPosition = transform.position;
    }

    void Update()
    {
        // Rotate the object around its up axis
        transform.Rotate(rotationSpeedXSelf * Time.deltaTime, rotationSpeedYSelf * Time.deltaTime, rotationSpeedZSelf * Time.deltaTime, Space.Self);

        transform.Rotate(rotationSpeedXWorld * Time.deltaTime, rotationSpeedYWorld * Time.deltaTime, rotationSpeedZWorld * Time.deltaTime, Space.World);

        // Create a bobbing motion up and down
        //timer += Time.deltaTime * bobbingSpeed;
        //float newY = startPosition.y + Mathf.Sin(timer) * bobbingAmount;
        //transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }


}
