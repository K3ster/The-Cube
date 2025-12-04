using UnityEngine;

public class CameraFollowZY : MonoBehaviour
{
    [SerializeField] private Transform target; // Obiekt gracza
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset = new Vector3(0, 2, -10);

    private void LateUpdate()
    {
        if (target == null) return;

        // Oblicz pozycję z ograniczeniem Y ≥ -1
        float targetY = Mathf.Max(target.position.y + offset.y, -99f);
        float targetX = target.position.x + offset.x;

        Vector3 desiredPosition = new Vector3(
            targetX, // X zostaje bez zmian
            targetY,
            target.position.z

        );

        // Płynne przesunięcie kamery
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}
