using UnityEngine;

public class Rotation : MonoBehaviour
{
    [SerializeField] float xSpeed;
    [SerializeField] float ySpeed;
    [SerializeField] float zSpeed;

    public void SetSpeeds(float x, float y, float z)
    {
        xSpeed = x;
        ySpeed = y;
        zSpeed = z;
    }

    void Update()
    {
        transform.Rotate(
            xSpeed * Time.deltaTime,
            ySpeed * Time.deltaTime,
            zSpeed * Time.deltaTime,
            Space.World);
    }
}
