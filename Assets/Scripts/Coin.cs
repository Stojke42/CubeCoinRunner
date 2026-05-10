using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int value = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerController player))
        {
            return;
        }

        GameManager.Instance.CollectCoin(value);
        Destroy(gameObject);
    }
}
