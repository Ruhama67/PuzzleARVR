
using UnityEngine;
using UnityEngine.SceneManagement;

public class MovingSpikes : MonoBehaviour
{
    [Header("Movement")]
    public float moveDistance = 2.4f;
    public float moveSpeed = 0.9f;
    public float retractedPauseTime = 1.4f;

    [Header("Direction")]
    public bool startMovingUp = false;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float direction = startMovingUp ? 1f : -1f;
        float travelTime = moveDistance / Mathf.Max(0.1f, moveSpeed);
        float cycleDuration = travelTime * 2f + retractedPauseTime;
        float t = Time.time % cycleDuration;

        float offset;
        if (t < travelTime)
        {
            offset = (t / travelTime) * moveDistance;
        }
        else if (t < travelTime + retractedPauseTime)
        {
            offset = moveDistance;
        }
        else
        {
            float returnT = (t - travelTime - retractedPauseTime) / travelTime;
            offset = (1f - returnT) * moveDistance;
        }

        transform.position = startPosition + Vector3.up * (offset * direction);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }
    }
}
