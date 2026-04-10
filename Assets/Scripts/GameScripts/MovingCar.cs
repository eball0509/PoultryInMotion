using UnityEngine;

public class MovingCar : MonoBehaviour
{
    public float speed = 5f;
    private bool moveRight;
    private float laneZ;

    public void SetDirection(bool moveRight)
    {
        this.moveRight = moveRight;
        laneZ = transform.position.z;
    }

    void Update()
    {
        float direction = moveRight ? 1f : -1f;
        transform.position += new Vector3(direction * speed * Time.deltaTime, 0, 0);
        transform.position = new Vector3(transform.position.x, transform.position.y, laneZ);
    }
}
