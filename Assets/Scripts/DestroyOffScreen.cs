using UnityEngine;

public class DestroyOffScreen : MonoBehaviour
{
    private Camera gameCamera;
    private void Awake() => gameCamera = Camera.main;

    private void Update()
    {
        if (gameCamera == null) return;
        Vector3 view = gameCamera.WorldToViewportPoint(transform.position);
        if (view.y < -0.12f) Destroy(gameObject);
    }
}
