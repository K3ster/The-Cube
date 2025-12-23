using UnityEngine;

public class ProjectileMover : MonoBehaviour
{
    private Vector3 direction;
    private float speed;
    private float lifeTime = 3f;

    public void Setup(Vector3 dir, float spd)
    {
        direction = dir;
        speed = spd;
        Destroy(gameObject, lifeTime); // Zniszcz po 3 sekundach
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    // Jeœli pocisk ma zadawaæ obra¿enia:
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Upewnij siê, ¿e gracz ma tag "Player"
        {
            Entity player = other.GetComponent<Entity>();
            if (player != null)
            {
                player.TakeDamage(transform); 
                Debug.Log("Pocisk trafi³ gracza!");
            }
            Destroy(gameObject);
        }
        else if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}