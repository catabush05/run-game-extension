using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    private float currentSpeed;
    private Vector3 startPosition;
    [SerializeField] private float moveDistance = 3f;
    [SerializeField] private bool moveHorizontal = true;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float offset = Mathf.Sin(Time.time * currentSpeed) * moveDistance;
        Vector3 newPosition = startPosition;

        if (moveHorizontal)
            newPosition.x += offset;
        else
            newPosition.y += offset;

        transform.position = newPosition;
    }

    public void UpdateSpeed(float newSpeed)
    {
        currentSpeed = newSpeed;
    }
}