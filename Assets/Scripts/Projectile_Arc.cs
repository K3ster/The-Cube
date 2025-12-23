using UnityEngine;

public class Projectile_Arc : MonoBehaviour
{
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private float flightDuration;
    private float arcHeight;
    private float progress = 0f;
    private bool isFlying = false;

    public void Setup(Vector3 target, float duration, float height)
    {
        startPosition = transform.position;
        targetPosition = target;
        flightDuration = duration;
        arcHeight = height;
        isFlying = true;

        // Zniszcz po czasie d³u¿szym ni¿ lot (zabezpieczenie)
        Destroy(gameObject, duration + 1f);
    }

    void Update()
    {
        if (!isFlying) return;

        // Zwiêkszamy postêp
        progress += Time.deltaTime / flightDuration;

        if (progress >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        // 1. Obliczamy NOW¥ pozycjê
        Vector3 nextPosition = Vector3.Lerp(startPosition, targetPosition, progress);
        float heightOffset = arcHeight * 4 * progress * (1 - progress);
        nextPosition.y += heightOffset;

        // --- TU JEST ZMIANA: ROTACJA ---
        // Obliczamy wektor kierunku: Gdzie bêdê (nextPosition) MINUS gdzie jestem teraz (transform.position)
        Vector3 direction = nextPosition - transform.position;

        // Jeœli wektor nie jest zerowy (¿eby unikn¹æ b³êdów), obracamy obiekt
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
        // -------------------------------

        // Aktualizujemy pozycjê
        transform.position = nextPosition;
    }

    void OnTriggerEnter(Collider other)
    {
        // Zabezpieczenie przed natychmiastowym wybuchem przy starcie z ziemi
        if (other.CompareTag("Ground") && progress < 0.1f) return;

        if (other.CompareTag("Player"))
        {
            Entity player = other.GetComponent<Entity>();
            if (player != null)
            {
                player.TakeDamage(transform);
            }
            Destroy(gameObject);
        }
        else if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}