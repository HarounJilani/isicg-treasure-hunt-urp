using UnityEngine;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class InteractionCoffre : MonoBehaviour
{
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

    [Header("Interface Indice")]
    public GameObject panelIndice;
    public TextMeshProUGUI texteIndiceUI;
    [TextArea(3, 5)]
    public string contenuDeLIndice = "Cherche la clairière où veillent les trois gardiens de pierre.";

    [Header("Objectif HUD")]
    public TextMeshProUGUI texteObjectifHUD;
    public string nouvelObjectif = "Objectif : Explorer la clairière des gardiens";

    [Header("Progression")]
    public EnigmeStatuesManager enigmeStatuesManager;

    private Animator animator;
    private Transform joueur;
    private bool estOuvert = false;
    private bool panneauAffiche = false;
    private bool promptCoffreAffiche = false;
    private float progression = 0f;

    private void Start()
    {
        animator = GetComponent<Animator>();
        GameObject objJoueur = GameObject.FindGameObjectWithTag("Player");
        if (objJoueur != null) joueur = objJoueur.transform;

        if (cercleChargement != null) cercleChargement.fillAmount = 0f;
        if (panelIndice != null) panelIndice.SetActive(false);
        if (panelInteraction != null) panelInteraction.SetActive(false);
    }

    private void Update()
    {
        if (panneauAffiche)
        {
            if (ToucheFermeturePressee())
            {
                panelIndice.SetActive(false);
                panneauAffiche = false;
                if (texteObjectifHUD != null) texteObjectifHUD.text = nouvelObjectif;
                if (enigmeStatuesManager != null) enigmeStatuesManager.enigmeDebloquee = true;
            }
            return;
        }

        if (estOuvert || estVerrouille || joueur == null)
        {
            if (promptCoffreAffiche)
            {
                if (panelInteraction != null) panelInteraction.SetActive(false);
                promptCoffreAffiche = false;
            }
            return;
        }

        // Calcul de la distance euclidienne entre le joueur et le coffre
        float distance = Vector3.Distance(transform.position, joueur.position);

        if (distance <= distanceInteraction)
        {
            if (panelInteraction != null && !promptCoffreAffiche)
            {
                if (texteInteractionUI != null) texteInteractionUI.text = "Maintenir [E] pour ouvrir le coffre";
                panelInteraction.SetActive(true);
                promptCoffreAffiche = true;
            }

            if (ToucheMaintenue())
            {
                // Addition de la fraction de temps écoulée depuis la dernière frame
                progression += Time.deltaTime / tempsPourOuvrir;
                cercleChargement.fillAmount = progression;

                if (progression >= 1f)
                {
                    OuvrirCoffre();
                }
            }
            else
            {
                // Réinitialisation si le joueur relâche la touche avant la fin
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
            }
            progression = 0f;
            cercleChargement.fillAmount = 0f;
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

    private bool ToucheFermeturePressee()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.eKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.E);
#endif
    }

    private void OuvrirCoffre()
    {
        estOuvert = true;
        cercleChargement.fillAmount = 0f;
        if (panelInteraction != null) panelInteraction.SetActive(false);
        promptCoffreAffiche = false;

        if (animator != null) animator.SetTrigger("open"); // Déclenche l'animation fournie par l'asset
        if (sourceAudio != null && sonOuverture != null) sourceAudio.PlayOneShot(sonOuverture);

        if (panelIndice != null)
        {
            if (texteIndiceUI != null)
            {
                texteIndiceUI.text = contenuDeLIndice + "\n\n<size=80%>[Appuyez sur E ou Échap pour fermer]</size>";
            }
            panelIndice.SetActive(true);
            panneauAffiche = true;
        }
    }
}