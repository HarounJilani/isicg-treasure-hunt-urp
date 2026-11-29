using UnityEngine;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class InteractionCoffre : MonoBehaviour
{
    [Header("Validation d'obstacle")]
    public Transform[] rochersValidationLac; // vide pour la zone 2
    public float rayonValidationRocher = 5f;
    public float distanceDetectionZone = 15f;
    public string objectifArriveeZone = ""; //"Objectif : battre le grand gobelin pour accéder au coffre"
    public string messageObstacleManquant = "Il faut finir l'obstacle du lac pour pouvoir l'ouvrir !";

    private bool obstacleValide = false;
    private bool objectifZoneAffiche = false;

    [Header("Paramètres d'interaction")]
    public float distanceInteraction = 3f;
    public float tempsPourOuvrir = 1.5f; // Temps de maintien nécessaire en secondes
    public bool estVerrouille = true;    // Géré par le GoblinGroupeManager

    [Header("Composants UI et Audio")]
    public Image cercleChargement;
    public AudioSource sourceAudio;
    public AudioClip sonOuverture;

    [Header("Invite d'interaction")]
    public GameObject panelInteraction;
    public TextMeshProUGUI texteInteractionUI;

    [Header("Contenu de l'indice")]
    [TextArea(3, 5)]
    public string contenuDeLIndice = "Cherche la clairière où veillent les trois gardiens de pierre.";

    [Header("Objectif HUD")]
    public TextMeshProUGUI texteObjectifHUD;
    public string nouvelObjectif = "Objectif : explorer la clairière des gardiens";

    [Header("Progression")]
    public bool estCoffreFinal = false; // à cocher uniquement sur le coffre de la fin du jeu
    public EnigmeStatuesManager enigmeStatuesManager;
    public bool estOuvert = false;

    private Animator animator;
    private Transform joueur;
    private bool promptCoffreAffiche = false;
    private bool enAttenteVictoire = false;
    private float progression = 0f;

    private void Start()
    {
        animator = GetComponent<Animator>();
        GameObject objJoueur = GameObject.FindGameObjectWithTag("Player");
        if (objJoueur != null) joueur = objJoueur.transform;

        if (cercleChargement != null) cercleChargement.fillAmount = 0f;
        if (panelInteraction != null) panelInteraction.SetActive(false);
    }

    private void Update()
    {
        // on déclenche la victoire dès que le joueur ferme la lettre du coffre final
        if (enAttenteVictoire && GameManagerUI.Instance != null && !GameManagerUI.Instance.EstEnLectureUI())
        {
            enAttenteVictoire = false;
            GameManagerUI.Instance.DeclencherVictoire();
            return;
        }

        // validation du passage sur l'un des derniers rochers du lac (Zone 3)
        bool aUnObstacle = rochersValidationLac != null && rochersValidationLac.Length > 0;
        if (aUnObstacle && !obstacleValide && joueur != null)
        {
            foreach (Transform rocher in rochersValidationLac)
            {
                if (rocher != null && Vector3.Distance(joueur.position, rocher.position) <= rayonValidationRocher)
                {
                    obstacleValide = true;
                    break;
                }
            }
        }

        if (estOuvert || joueur == null)
        {
            if (promptCoffreAffiche)
            {
                if (panelInteraction != null) panelInteraction.SetActive(false);
                promptCoffreAffiche = false;
            }
            return;
        }

        // on calcul de la distance euclidienne entre le joueur et le coffre
        float distance = Vector3.Distance(transform.position, joueur.position);

        // on met à jour de l'objectif HUD à l'arrivée dans la zone tant que le coffre est gardé
        if (estVerrouille && !objectifZoneAffiche && !string.IsNullOrEmpty(objectifArriveeZone))
        {
            if (distance <= distanceDetectionZone)
            {
                if (texteObjectifHUD != null) texteObjectifHUD.text = objectifArriveeZone;
                objectifZoneAffiche = true;
            }
        }

        // blocage tant que le ou les gobelins gardent le coffre
        if (estVerrouille)
        {
            if (promptCoffreAffiche)
            {
                if (panelInteraction != null) panelInteraction.SetActive(false);
                promptCoffreAffiche = false;
            }
            return;
        }

        bool blocageObstacle = aUnObstacle && !obstacleValide;

        if (distance <= distanceInteraction)
        {
            // gobelin battu mais obstacle du lac non validé
            if (blocageObstacle)
            {
                if (panelInteraction != null)
                {
                    if (texteInteractionUI != null) texteInteractionUI.text = messageObstacleManquant;
                    panelInteraction.SetActive(true);
                    promptCoffreAffiche = true;
                }
                return;
            }

            // coffre prêt à être ouvert
            if (panelInteraction != null && !promptCoffreAffiche)
            {
                if (texteInteractionUI != null) texteInteractionUI.text = "Maintenir [E] pour ouvrir le coffre";
                panelInteraction.SetActive(true);
                promptCoffreAffiche = true;
            }

            if (ToucheMaintenue())
            {
                progression += Time.deltaTime / tempsPourOuvrir;
                cercleChargement.fillAmount = progression;

                if (progression >= 1f)
                {
                    OuvrirCoffre();
                }
            }
            else
            {
                progression = 0f;
                cercleChargement.fillAmount = 0f;
            }
        }
        else
        {
            if (promptCoffreAffiche)
            {
                if (panelInteraction != null) panelInteraction.SetActive(false);
                promptCoffreAffiche = false;
                progression = 0f;
                if (cercleChargement != null) cercleChargement.fillAmount = 0f;
            }
        }
    }

    private bool ToucheMaintenue()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.isPressed;
#else
        return Input.GetKey(KeyCode.E);
#endif
    }

    private void OuvrirCoffre()
    {
        estOuvert = true;
        cercleChargement.fillAmount = 0f;
        if (panelInteraction != null) panelInteraction.SetActive(false);
        promptCoffreAffiche = false;

        if (animator != null) animator.SetTrigger("open");
        if (sourceAudio != null && sonOuverture != null) sourceAudio.PlayOneShot(sonOuverture);

        if (enigmeStatuesManager != null) enigmeStatuesManager.enigmeDebloquee = true;

        if (GameManagerUI.Instance != null)
        {
            GameManagerUI.Instance.AfficherIndice(contenuDeLIndice);
            GameManagerUI.Instance.MettreAJourObjectif(nouvelObjectif);
            if (estCoffreFinal) enAttenteVictoire = true;
        }
    }
}