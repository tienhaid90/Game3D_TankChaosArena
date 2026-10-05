using UnityEngine;

public class RotateModel : MonoBehaviour
{
    public float rotationSpeed = 45.0f; // Rotation speed in degrees per second
    // Update is called once per frame
    void Update()
    {
        this.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}
