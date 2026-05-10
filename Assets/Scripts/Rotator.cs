using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private Vector3 speed = new Vector3(0f, 90f, 0f);

    private void Update()
    {
        transform.Rotate(speed * Time.deltaTime, Space.World);
    }
}
