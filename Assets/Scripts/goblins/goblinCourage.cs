using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class GoblinCourage : MonoBehaviour
{
    [Header("Paramètres GDD")]
    public float courage = 100f;
    public float rayonPatrouille = 4f;
    public Transform pointDeFuite; // L'endroit où ils fuient hors de l'écran

    private NavMeshAgent agent;
    private Animator animator;
    private Vector3 pointDepart;
    
    private bool enFuite = false;
    private bool enPauseCoup = false; // Bloque le mouvement pendant qu'il prend un coup

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        pointDepart = transform.position;

        AllerVersNouveauPointPatrouille();
    }

    private void Update()
    {
        if (enFuite || enPauseCoup) return;

        // Si le gobelin est arrivé à destination de sa patrouille, il cherche un nouveau point
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            AllerVersNouveauPointPatrouille();
        }

        // Active l'animation de marche si la vitesse est supérieure à 0.1
        if (animator != null)
        {
            animator.SetBool("Marche", agent.velocity.magnitude > 0.1f);
        }
    }

    private void AllerVersNouveauPointPatrouille()
    {
        // Génère un point aléatoire autour de sa position initiale
        Vector3 directionAleatoire = Random.insideUnitSphere * rayonPatrouille;
        directionAleatoire += pointDepart;

        NavMeshHit hit;
        // Trouve le point valide le plus proche sur le NavMesh (la zone bleue)
        if (NavMesh.SamplePosition(directionAleatoire, out hit, rayonPatrouille, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    // Fonction appelée par l'épée/main du joueur ou par un piège environnemental
    public void SubirCoupEtRecul(float baisseCourage, Vector3 directionRecul)
    {
        if (enFuite) return;

        courage -= baisseCourage;
        
        if (animator != null) animator.SetTrigger("PeurOuCoup");

        if (courage <= 0)
        {
            DeclencherFuite();
        }
        else
        {
            StartCoroutine(PauseSuiteAuCoup(directionRecul));
        }
    }

    private IEnumerator PauseSuiteAuCoup(Vector3 recul)
    {
        enPauseCoup = true;
        agent.ResetPath(); // Le gobelin s'arrête instantanément de marcher
        
        // Applique un léger recul physique contrôlé (le NavMeshAgent n'aime pas la physique classique)
        agent.Move(recul * 0.5f); 

        // Attend 1.2 secondes (le temps de jouer l'animation "hit")
        yield return new WaitForSeconds(1.2f); 
        
        enPauseCoup = false;
        AllerVersNouveauPointPatrouille();
    }

    public void DeclencherFuite()
    {
        if (enFuite) return;
        enFuite = true;

        if (animator != null) animator.SetBool("Fuit", true);
        
        agent.speed = 5.5f; // Il court plus vite sous la panique

        if (pointDeFuite != null)
        {
            agent.SetDestination(pointDeFuite.position);
        }
    }
}