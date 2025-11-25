using UnityEngine;

public class BallController : MonoBehaviour
{
    public Rigidbody2D rb;

    [Header("Possesso Palla")]
    public PlayerController owner; // giocatore che possiede la palla, null se nessuno

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Kick(Vector2 direction, float force)
    {
        owner = null; // quando la calci, nessuno la controlla
        rb.isKinematic = false;
        rb.velocity = Vector2.zero;
        rb.AddForce(direction * force, ForceMode2D.Impulse);
    }

    void Update()
    {
        if (owner != null)
        {
            rb.isKinematic = true;
            Vector2 offset = new Vector2(0.3f, 0);
            transform.position = (Vector2)owner.transform.position + offset * (owner.isHomeTeam ? 1 : -1);
        }
        else
        {
            rb.isKinematic = false;
        }
    }
}

