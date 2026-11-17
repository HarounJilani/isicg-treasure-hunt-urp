using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class GoblinCourage : MonoBehaviour
{
    [Header("Paramètres GDD")]
    public float courage = 100f;
    public float rayonPatrouille = 4f;
    public Transform pointDeFuite; 

    private NavMeshAgent agent;
    private Animator animator;
    private Vector3 pointDepart;
    
    private bool enFuite = false;
    private bool enPauseCoup = false; 

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        pointDepart = transform.position;

        AllerVersNouveauPointPatrouille();
    }

    private void Update()
    {
        if (enFuite)
        {
            if (pointDeFuite != null && Vector3.Distance(transform.position, pointDeFuite.position) <= 2.5f)
            {
                gameObject.SetActive(false);
            }
            return;
        }

        if (enPauseCoup) return;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            AllerVersNouveauPointPatrouille();
        }

        if (animator != null)
        {
            animator.SetBool("Marche", agent.velocity.magnitude > 0.1f);
        }
    }

    private void AllerVersNouveauPointPatrouille()
    {
        Vector3 directionAleatoire = Random.insideUnitSphere * rayonPatrouille;
        directionAleatoire += pointDepart;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(directionAleatoire, out hit, rayonPatrouille, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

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
            // On lance la séquence de pause qui gère l'animation, ET la physique de recul
            StartCoroutine(PauseSuiteAuCoup(directionRecul));
        }
    }

    private IEnumerator PauseSuiteAuCoup(Vector3 recul)
    {
        enPauseCoup = true;
        
        if (agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.ResetPath(); 
        }
        
        // Déclenche le glissement physique (Coroutine parallèle)
        StartCoroutine(AppliquerReculPhysique(recul, 12.5f)); 

        // Met le gobelin en pause le temps de son animation d'étourdissement
        yield return new WaitForSeconds(1.2f); 
        
        enPauseCoup = false;
        AllerVersNouveauPointPatrouille();
    }

    // NOUVELLE COROUTINE : Calcule le glissement continu
    private IEnumerator AppliquerReculPhysique(Vector3 directionDuCoup, float forceInitiale)
    {
        float dureeRecul = 0.4f; 
        float tempsEcoule = 0f;

        directionDuCoup.y = 0;
        directionDuCoup.Normalize();

        while (tempsEcoule < dureeRecul)
        {
            tempsEcoule += Time.deltaTime;
            
            float forceActuelle = Mathf.Lerp(forceInitiale, 0f, tempsEcoule / dureeRecul);
            
            if (agent.isActiveAndEnabled && agent.isOnNavMesh)
            {
                agent.Move(directionDuCoup * forceActuelle * Time.deltaTime);
            }

            yield return null; 
        }
    }

    public void DeclencherFuite()
    {
        if (enFuite) return;
        enFuite = true;

        if (animator != null) 
        {
            animator.SetBool("Marche", false); 
            animator.SetBool("Fuit", true);
        }
        
        agent.speed = 5.5f; 
        agent.stoppingDistance = 0f; 

        if (pointDeFuite != null)
        {
            agent.SetDestination(pointDeFuite.position);
        }
    }
}