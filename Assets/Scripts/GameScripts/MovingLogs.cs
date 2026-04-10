using UnityEngine;

public class MovingLogs : MonoBehaviour
{
    public float speed = 2f;
    public bool moveRight = true;

    public float laneMinX = -15f;
    public float laneMaxX = 15f;

    private Vector3 lastPosition;
    private Vector3 moveDelta;

    void Start()
    {
        lastPosition = transform.position;
    }

    void Update()
    {
        lastPosition = transform.position;

        float direction = moveRight ? 1f : -1f;
        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);

        moveDelta = transform.position - lastPosition;

        // Wrap around when going out of bounds
        if (transform.position.x > laneMaxX && moveRight)
        {
            transform.position = new Vector3(laneMinX, transform.position.y, transform.position.z);
        }
        else if (transform.position.x < laneMinX && !moveRight)
        {
            transform.position = new Vector3(laneMaxX, transform.position.y, transform.position.z);
        }
    }

    public Vector3 GetMoveDelta()
    {
        return moveDelta;
    }

    public void SetDirection(bool toRight)
    {
        moveRight = toRight;
    }
}
