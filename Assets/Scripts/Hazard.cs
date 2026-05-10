using UnityEngine;

public class Hazard : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerController player))
        {
            return;
        }

        player.SetInputEnabled(false);
        GameManager.Instance.GameOver();
    }
}
