using UnityEngine;

public class PlayerCatcher : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        DropItem item = other.GetComponent<DropItem>();
        if (item == null || GameDirector.Instance == null || GameDirector.Instance.IsGameOver) return;
        GameDirector.Instance.AddMoney(item.value);
        Destroy(other.gameObject);
    }
}
