using UnityEngine;
using UnityEngine.UI;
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

    private Animator animator;
    private Transform joueur;
    private bool estOuvert = false;
    private float progression = 0f;

    private void Start()
    {
        animator = GetComponent<Animator>();
        GameObject objJoueur = GameObject.FindGameObjectWithTag("Player");
        if (objJoueur != null) joueur = objJoueur.transform;

        if (cercleChargement != null) cercleChargement.fillAmount = 0f;
    }

    private void Update()
    {
        if (estOuvert || estVerrouille || joueur == null) return;

        // Calcul de la distance euclidienne entre le joueur et le coffre
        float distance = Vector3.Distance(transform.position, joueur.position);

        if (distance <= distanceInteraction)
        {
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

    private void OuvrirCoffre()
    {
        estOuvert = true;
        cercleChargement.fillAmount = 0f;

        if (animator != null) animator.SetTrigger("open"); // Déclenche l'animation fournie par l'asset
        if (sourceAudio != null && sonOuverture != null) sourceAudio.PlayOneShot(sonOuverture);

        Debug.Log("Indice 1 trouvé : Le joueur a récupéré la récompense.");
    }
}