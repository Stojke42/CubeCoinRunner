using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 26f, -42f);
    [SerializeField] private float smoothTime = 0.3f;
    [SerializeField] private float fieldOfView = 76f;
    [SerializeField] private Vector3 fixedRotation = new Vector3(31f, 0f, 0f);
    [SerializeField] private float lookAheadDistance = 18f;

    private Camera cameraComponent;
    private Vector3 focusPoint;
    private Vector3 velocity;

    private void Awake()
    {
        offset = new Vector3(0f, 26f, -42f);
        smoothTime = 0.3f;
        fieldOfView = 76f;
        fixedRotation = new Vector3(31f, 0f, 0f);
        lookAheadDistance = 18f;

        cameraComponent = GetComponent<Camera>();
        cameraComponent.orthographic = false;
        cameraComponent.fieldOfView = fieldOfView;
        transform.rotation = Quaternion.Euler(fixedRotation);
    }

    private void Start()
    {
        FindTargetIfMissing();

        if (target == null)
        {
            return;
        }

        focusPoint = FlattenTargetPosition();
        transform.position = focusPoint + offset;
    }

    private void LateUpdate()
    {
        FindTargetIfMissing();

        if (target == null)
        {
            return;
        }

        Vector3 targetPoint = FlattenTargetPosition();
        focusPoint = Vector3.SmoothDamp(focusPoint, targetPoint, ref velocity, smoothTime);

        transform.position = focusPoint + offset;
        transform.rotation = Quaternion.Euler(fixedRotation);
        cameraComponent.orthographic = false;
        cameraComponent.fieldOfView = fieldOfView;
    }

    private Vector3 FlattenTargetPosition()
    {
        return new Vector3(target.position.x, 0f, target.position.z + lookAheadDistance);
    }

    private void FindTargetIfMissing()
    {
        if (target != null)
        {
            return;
        }

        GameObject player = GameObject.Find("Player");

        if (player != null)
        {
            target = player.transform;
            focusPoint = FlattenTargetPosition();
        }
    }
}
