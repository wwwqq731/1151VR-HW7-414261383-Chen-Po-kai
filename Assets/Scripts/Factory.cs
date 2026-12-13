using UnityEngine;

public class Factory : MonoBehaviour
{
    [Header("掉落物 Prefab")]
    public GameObject goldPrefab;
    public GameObject silverPrefab;
    public GameObject copperPrefab;
    [Header("產生參數")]
    [Min(0.1f)] public float interval = 0.8f;
    [Min(0.1f)] public float speed = 4f;
    [Header("抽選權重（數值越大越常出現）")]
    [Min(0f)] public float goldRate = 1f;
    [Min(0f)] public float silverRate = 3f;
    [Min(0f)] public float copperRate = 6f;
    private float elapsed;
    private Camera gameCamera;

    private void Awake() => gameCamera = Camera.main;

    private void Update()
    {
        if (GameDirector.Instance == null || GameDirector.Instance.IsGameOver) return;
        elapsed += Time.deltaTime;
        if (elapsed >= interval) { elapsed = 0f; Spawn(); }
    }

    private void Spawn()
    {
        float total = goldRate + silverRate + copperRate;
        if (total <= 0f) return;
        float roll = Random.value * total;
        GameObject prefab = roll < goldRate ? goldPrefab :
            roll < goldRate + silverRate ? silverPrefab : copperPrefab;
        if (prefab == null) return;
        float halfWidth = gameCamera != null ? gameCamera.orthographicSize * gameCamera.aspect : 7f;
        float x = Random.Range(-halfWidth + 0.5f, halfWidth - 0.5f);
        float y = gameCamera != null ? gameCamera.ViewportToWorldPoint(new Vector3(0.5f, 1.08f, 10f)).y : 5f;
        GameObject item = Instantiate(prefab, new Vector3(x, y, 0f), Quaternion.identity);
        Rigidbody body = item.GetComponent<Rigidbody>();
        if (body != null) { body.useGravity = false; body.linearVelocity = Vector3.down * speed; }
    }
}
