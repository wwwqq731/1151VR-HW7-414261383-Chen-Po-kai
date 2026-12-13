using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float horizontalMargin = 0.8f;
    private Camera gameCamera;

    private void Awake() => gameCamera = Camera.main;

    private void Update()
    {
        if (GameDirector.Instance != null && GameDirector.Instance.IsGameOver) return;
        float input = Input.GetAxisRaw("Horizontal");
        Vector3 pos = transform.position;
        pos.x += input * speed * Time.deltaTime;
        if (gameCamera != null)
        {
            float halfWidth = gameCamera.orthographicSize * gameCamera.aspect;
            pos.x = Mathf.Clamp(pos.x, gameCamera.transform.position.x - halfWidth + horizontalMargin,
                gameCamera.transform.position.x + halfWidth - horizontalMargin);
        }
        transform.position = pos;
    }
}
