using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class GoblinCourage : MonoBehaviour
{
    [Header("Paramètres")]
    public float courage = 100f;
    public float rayonPatrouille = 4f;
    public float distanceDetection = 6f;
    public float vitesseFuite = 5.5f;
    public Transform pointDeFuite;
    public InteractionCoffre coffreADeverrouiller;

    [Header("Attaque")]
    public float degatsAttaque = 15f;
    public float distanceAttaque = 1.8f;
    public float delaiEntreAttaques = 1.5f;

    [Header("Audio")]
    public AudioSource sourceAudio;
    public AudioClip sonAttaque;

    private NavMeshAgent agent;
    private Animator animator;
    private Transform joueur;
    private SanteJoueur santeJoueur;
    private Vector3 pointDepart;

    private bool enFuite = false;
    private bool enPauseCoup = false;
    private float tempsProchaineAttaque = 0f;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        pointDepart = transform.position;
        if (sourceAudio == null) sourceAudio = GetComponent<AudioSource>();

        GameObject objJoueur = GameObject.FindGameObjectWithTag("Player");
        if (objJoueur != null)
        {
            joueur = objJoueur.transform;
            santeJoueur = objJoueur.GetComponent<SanteJoueur>();
        }

        AllerVersNouveauPointPatrouille();
    }

    private void Update()
    {
        if (enFuite)
        {
            if (pointDeFuite != null)
            {
                Vector3 posGobelin = new Vector3(transform.position.x, 0f, transform.position.z);
                Vector3 posFuite = new Vector3(pointDeFuite.position.x, 0f, pointDeFuite.position.z);

                if (Vector3.Distance(posGobelin, posFuite) <= 3.5f)
                {
                    gameObject.SetActive(false);
                }
            }
            return;
        }

        if (enPauseCoup) return;

        if (joueur != null)
        {
            float distanceJoueur = Vector3.Distance(transform.position, joueur.position);
            if (distanceJoueur <= distanceDetection)
            {
                agent.SetDestination(joueur.position);

                if (distanceJoueur <= distanceAttaque && Time.time >= tempsProchaineAttaque)
                {
                    if (santeJoueur != null)
                    {
                        santeJoueur.SubirDegats(degatsAttaque);
                    }
                    if (animator != null) animator.SetTrigger("Attaque");
                    if (sourceAudio != null && sonAttaque != null) sourceAudio.PlayOneShot(sonAttaque);

                    tempsProchaineAttaque = Time.time + delaiEntreAttaques;
                }
            }
            else if (!agent.pathPending && agent.remainingDistance < 0.5f)
            {
                AllerVersNouveauPointPatrouille();
            }
        }
        else if (!agent.pathPending && agent.remainingDistance < 0.5f)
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

        StartCoroutine(AppliquerReculPhysique(recul, 12.5f));

        yield return new WaitForSeconds(1.2f);

        enPauseCoup = false;

        if (!enFuite)
        {
            AllerVersNouveauPointPatrouille();
        }
    }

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
        enPauseCoup = false;

        StopAllCoroutines();

        if (coffreADeverrouiller != null)
        {
            coffreADeverrouiller.estVerrouille = false;

            Animator animCoffre = coffreADeverrouiller.GetComponent<Animator>();
            if (animCoffre != null)
            {
                animCoffre.SetBool("bounce", true);
            }
        }

        if (animator != null)
        {
            animator.SetBool("Marche", false);
            animator.SetBool("Fuit", true);
        }

        agent.speed = vitesseFuite;
        agent.stoppingDistance = 0f;

        if (pointDeFuite != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.SetDestination(pointDeFuite.position);
        }
    }

    public void AppliquerDifficulte(float multDegats, float multVitesse, float multCooldown)
    {
        degatsAttaque *= multDegats;
        delaiEntreAttaques *= multCooldown;

        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.speed *= multVitesse;
        }
    }
}