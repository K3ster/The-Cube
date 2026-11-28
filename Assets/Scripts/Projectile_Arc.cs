using UnityEngine;
using System.Collections;

public class Projectile_Arc : MonoBehaviour
{
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private float flightDuration;
    private float arcHeight;

    // ZMIENNA, KTÓR¥ MUSISZ RESETOWAÆ:
    private float timeElapsed = 0f;
    private bool isFlying = false;

    public void Setup(Vector3 target, float duration, float height)
    {
        // 1. Ustawienie nowych danych
        startPosition = transform.position;
        targetPosition = target;
        flightDuration = duration;
        arcHeight = height;

        // 2. KLUCZOWE: Reset stanu "zu¿ytego" obiektu
        timeElapsed = 0f; // Zerujemy licznik czasu!
        isFlying = true;  // Pozwalamy mu znowu lataæ

        // 3. Obs³uga wy³¹czania (zamiast Destroy)
        StopAllCoroutines(); // Zatrzymaj stare liczniki, jeœli jakieœ wisz¹
        StartCoroutine(DisableAfterLifeTime(duration + 0.2f)); // Dodajemy margines b³êdu
    }

    void Update()
    {
        if (!isFlying) return;

        // Zwiêkszamy licznik
        timeElapsed += Time.deltaTime;

        // Obliczamy % drogi (0 do 1)
        float linearT = timeElapsed / flightDuration;

        if (linearT >= 1f)
        {
            // Dolecia³ do koñca
            isFlying = false;
            // Tu mo¿na dodaæ efekt wybuchu
            gameObject.SetActive(false); // Wy³¹czamy go
            return;
        }

        // Matematyka paraboli (dla przypomnienia)
        float heightOffset = Mathf.Sin(Mathf.PI * linearT) * arcHeight;
        Vector3 currentPos = Vector3.Lerp(startPosition, targetPosition, linearT);
        currentPos.y += heightOffset;

        transform.position = currentPos;
    }

    // Zamiast Destroy u¿ywamy tego:
    private IEnumerator DisableAfterLifeTime(float time)
    {
        yield return new WaitForSeconds(time);
        if (gameObject.activeInHierarchy)
        {
            gameObject.SetActive(false);
        }
    }

    // Jeœli pocisk ma kolizjê (np. Trigger), te¿ musisz go wy³¹czyæ, a nie niszczyæ
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Entity player = other.GetComponent<Entity>();
            if (player != null) player.TakeDamage(transform);

            gameObject.SetActive(false); // Wy³¹cz po trafieniu
        }
    }
}