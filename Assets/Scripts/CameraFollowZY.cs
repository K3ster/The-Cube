using UnityEngine;

public class CameraFollowZY : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset = new Vector3(0, 2, -10);

    [Header("Limity Kamery")]
    [SerializeField] private float minY = -10f; // Dolna granica
    [SerializeField] private float maxY = 100f; // Górna granica
    [SerializeField] private float minZ = -50f; // Tylna granica
    [SerializeField] private float maxZ = 50f;  // Przednia granica

    private void LateUpdate()
    {
        if (target == null) return;

        // 1. Obliczamy pozycję Y i Z, ale zamykamy je w klatce (Clamp)
        // Jeśli pozycja wyjdzie poza min/max, zostanie przycięta do granicy.

        float rawY = target.position.y + offset.y;
        float clampedY = Mathf.Clamp(rawY, minY, maxY);

        // W oryginalnym kodzie brałeś "czyste" Z gracza, więc tu też tak robię:
        float rawZ = target.position.z;
        float clampedZ = Mathf.Clamp(rawZ, minZ, maxZ);

        float targetX = target.position.x + offset.x; // X bez zmian

        Vector3 desiredPosition = new Vector3(
            targetX,
            clampedY,
            clampedZ
        );

        // 2. Płynny ruch do wyliczonej (i ograniczonej) pozycji
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}