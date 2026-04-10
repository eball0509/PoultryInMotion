using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float hopDistance = 1f;
    public float hopDuration = 0.2f;
    public float hopHeight = 0.3f;
    public int numberOfLanes = 12;
    public int laneWidth = 1;

    private bool isHopping = false;
    private int currentLane;
    private float playerY = 0.5f;
    private MovingLogs currentLog = null;
    private float logCheckOffset = 0.1f;

    // Reference to DeathScreenUI to show death screen on player death
    public DeathScreenUI deathScreenUI;

    void Start()
    {
        currentLane = numberOfLanes / 2;
        Vector3 startPos = new Vector3(currentLane * laneWidth, playerY, 0);
        transform.position = startPos;
    }

    void Update()
    {
        if (isHopping) return;

        int horizontal = 0;
        int vertical = 0;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) vertical = 1;
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) horizontal = -1;
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) vertical = -1;
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) horizontal = 1;

        if (horizontal != 0)
        {
            int newLane = Mathf.Clamp(currentLane + horizontal, 0, numberOfLanes - 1);
            if (newLane != currentLane)
            {
                Vector3 nextPos = new Vector3(newLane * laneWidth, playerY, transform.position.z);
                if (!IsBlocked(nextPos))
                {
                    currentLane = newLane;
                    StartCoroutine(HopTo(nextPos));
                }
            }
        }
        else if (vertical != 0)
        {
            Vector3 nextPos = transform.position + new Vector3(0, 0, vertical * hopDistance);
            nextPos.y = playerY;

            if (!IsBlocked(nextPos))
            {
                StartCoroutine(HopTo(nextPos));
            }
        }

        CheckLogAndWater();
    }

    void LateUpdate()
    {
        if (currentLog != null)
        {
            transform.position += currentLog.GetMoveDelta();
        }
    }

    bool IsBlocked(Vector3 targetPos)
    {
        Vector3 checkCenter = targetPos + new Vector3(0, 0.5f, 0);
        Vector3 halfExtents = new Vector3(0.45f, 0.45f, 0.45f);
        return Physics.CheckBox(checkCenter, halfExtents);
    }

    IEnumerator HopTo(Vector3 newPos)
    {
        isHopping = true;
        Vector3 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < hopDuration)
        {
            float t = elapsed / hopDuration;
            Vector3 pos = Vector3.Lerp(startPos, newPos, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * hopHeight;
            transform.position = pos;
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = newPos;
        isHopping = false;

        ScoreManager.Instance.TryIncreaseScore(Mathf.FloorToInt(transform.position.z));
    }

    void CheckLogAndWater()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out hit, 1f))
        {
            GameObject hitObject = hit.collider.gameObject;

            if (hitObject.CompareTag("Log"))
            {
                currentLog = hitObject.GetComponent<MovingLogs>();
            }
            else
            {
                currentLog = null;

                if (hitObject.CompareTag("Water"))
                {
                    // Player died by falling in water - show death screen
                    int finalScore = ScoreManager.Instance.CurrentScore;
                    if (deathScreenUI != null)
                        deathScreenUI.Show(finalScore);
                    else
                        Debug.LogError("DeathScreenUI reference not set on PlayerMovement.");

                    // Optionally, disable player controls here
                    isHopping = true;
                }
            }
        }
        else
        {
            currentLog = null;
        }
    }
}
