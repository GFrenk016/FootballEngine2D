using UnityEngine;
using System.Linq;

public enum TeamPhase
{
    Attacking,
    Defending
}

public class MatchEngine : MonoBehaviour
{
    public PlayerController[] homePlayers;
    public PlayerController[] awayPlayers;
    public BallController ball;

    private TeamPhase homePhase;
    private TeamPhase awayPhase;

    public float tickInterval = 0.2f; // intervallo di tick in secondi
    public float possessionRadius = 0.6f; // raggio per il possesso palla
    public float tackleRadius = 0.4f;   // raggio per il tackle


    // MATCH LOOP
    void Start()
    {
        Debug.Log("MatchEngine START");
        InvokeRepeating(nameof(Tick), 0f, tickInterval); 
    }

    void Tick()
    {
        if (ball == null) return;

        Debug.Log($"Tick - home: {homePlayers.Length}, away: {awayPlayers.Length}");

        var allPlayers = homePlayers.Concat(awayPlayers).ToArray();
        UpdateBallPossession(allPlayers);
        UpdateTeamPhases();
        UpdateDefenseLogic();
        // UpdateAttackLogic();
    }

    // POSSESSO PALLA
    void UpdateBallPossession(PlayerController[] allPlayers)
    {
        PlayerController closest = null;
        float minDist = float.MaxValue;

        foreach (var p in allPlayers)
        {
            if (p == null) continue;

            float dist = Vector2.Distance(p.transform.position, ball.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = p;
            }
        }

        if (closest != null && minDist < possessionRadius)
        {
            // questo giocatore prende possesso della palla
            ball.owner = closest;
        }
        else
        {
            // nessuno ha possesso della palla
            ball.owner = null;
        }
    }

    void UpdateTeamPhases()
    {
        if (ball.owner == null)
        {
            // palla libera, entrambe le squadre in difesa
            homePhase = TeamPhase.Defending;
            awayPhase = TeamPhase.Defending;
        }
        else if (ball.owner.isHomeTeam)
        {
            homePhase = TeamPhase.Attacking;
            awayPhase = TeamPhase.Defending;
        }
        else
        {
            homePhase = TeamPhase.Defending;
            awayPhase = TeamPhase.Attacking;
        }
    }

    // LOGICA DI DIFESA
    void UpdateDefenseLogic()
    {
        // Se nessuno ha la palla, difesa "di posizione"
        Vector2 ballPos = ball.transform.position;
        Vector2 ballOwnerPos = ball.owner != null ? (Vector2)ball.owner.transform.position : ballPos;

        // Difesa squadra di casa
        if (homePhase == TeamPhase.Defending)
        {
            var closestHome = FindClosest(homePlayers, ballOwnerPos);
            foreach (var p in homePlayers)
            {
                if (p == null) continue;
                UpdateSingleDefender(p, closestHome, ballOwnerPos, isHomeTeam: true);
            }
        }

        // Difesa squadra ospite
        if (awayPhase == TeamPhase.Defending)
        {
            var closestAway = FindClosest(awayPlayers, ballOwnerPos);
            foreach (var p in awayPlayers)
            {
                if (p == null) continue;
                UpdateSingleDefender(p, closestAway, ballOwnerPos, isHomeTeam: false);
            }
        }
    }

    PlayerController FindClosest(PlayerController[] players, Vector2 target) {
        PlayerController closest = null;
        float minDist = float.MaxValue;

        foreach (var p in players)
        {
            if (p == null) continue;

            float dist = Vector2.Distance(p.transform.position, target);
            if (dist < minDist)
            {
                minDist = dist;
                closest = p;
            }
        }

        return closest;
    }

    void UpdateSingleDefender(
        PlayerController p,
        PlayerController closestToBall,
        Vector2 ballOwnerPos,
        bool isHomeTeam
    ) {
        // 1) Se è il più vicino alla palla → va in pressing
        if (closestToBall != null && p == closestToBall)
        {
            p.targetPosition = ballOwnerPos;

            // Se è molto vicino → prova il contrasto
            float dist = Vector2.Distance(p.transform.position, ballOwnerPos);
            if (dist < tackleRadius && ball.owner != null && ball.owner.isHomeTeam != p.isHomeTeam)
            {
                TryTackle(p);
            }

            return;
        }

        // 2) Altrimenti: difesa di posizione
        // zona base centrata su homePosition, ma si adatta un po' alla palla
        Vector2 home = p.homePosition;

        // spostamento verso la palla, ma limitato
        Vector2 towardBall = ballOwnerPos - home;
        float maxOffset = 3f; // raggio max della zona rispetto alla homePosition
        if (towardBall.magnitude > maxOffset)
        {
            towardBall = towardBall.normalized * maxOffset;
        }

        Vector2 zoneTarget = home + towardBall;

        // manteniamolo un po' "tra palla e porta"
        float goalX = isHomeTeam ? -8f : 8f; // ipotizziamo porta sinistra/destra
        Vector2 goalPos = new Vector2(goalX, 0f);
        Vector2 mid = (ballOwnerPos + goalPos) / 2f;

        // media tra zona e linea tra palla e porta
        Vector2 finalTarget = Vector2.Lerp(zoneTarget, mid, 0.4f);

        p.targetPosition = finalTarget;
    }

    void TryTackle(PlayerController defender)
    {
        if (ball.owner == null) return;
        if (ball.owner.isHomeTeam == defender.isHomeTeam) return;

        float successChance = 0.6f; // 60% di successo
        if (Random.value < successChance)
        {
            // Ruba palla
            ball.owner = defender;
            Debug.Log(defender.name + " ha rubato palla!");
        }
        else
        {
            // Fallo/mancato contrasto – per ora solo logghiamo
            Debug.Log(defender.name + " ha fallito il contrasto.");
        }
    }

    // LOGICA DI ATTACCO

    // void UpdateAttackLogic()
    // {
        
    // }
}