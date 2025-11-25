using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;

    [Header("Team")]
    public bool isHomeTeam = true;   // true = squadra di sinistra, false = destra

    [Header("Positions")]
    public Vector2 homePosition;     // posizione base in campo
    public Vector2 targetPosition;   // dove vuole andare adesso

    void Start()
    {
        // se non è settata, prendi la posizione iniziale come home
        if (homePosition == Vector2.zero)
        {
            homePosition = transform.position;
        }

        targetPosition = transform.position;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );
    }
}
