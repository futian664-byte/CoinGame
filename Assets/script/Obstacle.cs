using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public Vector3 moveDirection = new Vector3(1f, 0f, 0f);
    public float distance = 3f;
    public float speed = 2f;
    public float timePenalty = 3f;
    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.position = startPos
            + moveDirection.normalized * Mathf.Sin(Time.time * speed) * distance;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMove>() != null)
        {
            ScoreDisplay.penalty += timePenalty;
        }
    }
}