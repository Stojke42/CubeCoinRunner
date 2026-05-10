using UnityEngine;

public class TrafficCar : MonoBehaviour
{
    private Vector3 startPoint;
    private Vector3 endPoint;
    private float speed;
    private bool movingToEnd = true;

    public void Configure(Vector3 start, Vector3 end, float movementSpeed)
    {
        startPoint = start;
        endPoint = end;
        speed = movementSpeed;
        transform.position = startPoint;
        FaceMovementDirection();
    }

    private void Update()
    {
        Vector3 target = movingToEnd ? endPoint : startPoint;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.05f)
        {
            movingToEnd = !movingToEnd;
            FaceMovementDirection();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerController player))
        {
            return;
        }

        player.SetInputEnabled(false);
        GameManager.Instance.GameOver();
    }

    private void FaceMovementDirection()
    {
        Vector3 target = movingToEnd ? endPoint : startPoint;
        Vector3 direction = target - transform.position;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = endPoint - startPoint;
        }

        transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
    }
}
