using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MenhirInteractable : MonoBehaviour
{
    [Header("Réferences de la zone 1")]
    public GameObject pontRunique;
    public GameObject murMagique;

    [Header("Audio")]
    public AudioSource sourceAudio;
    public AudioClip sonActivationPont;

    [TextArea(3, 6)]
    public string messageObstacle =
        "Les eaux de cette rivière sont glacées et maudites : nul ne peut les traverser à la nage.\n\n" +
        "[Indice de la forêt] : La rune s'éveille au contact de votre sang elfique. La barrière se dissipe et un pont émerge sur les flots.";

    public string prochainObjectif = "Objectif : traversez le pont runique et explorez l'autre rive.";

    private bool joueurProche = false;
    private bool pontActive = false;

    private void Update()
    {
        if (!joueurProche || GameManagerUI.Instance == null) return;
        if (GameManagerUI.Instance.EstEnLectureUI()) return;

        if (EstToucheEPressee())
        {
            ActiverMenhir();
        }
    }

    private bool EstToucheEPressee()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }

    private void ActiverMenhir()
    {
        GameManagerUI.Instance.AfficherIndice(messageObstacle);

        if (!pontActive)
        {
            if (pontRunique != null)
                pontRunique.SetActive(true);

            if (murMagique != null)
                murMagique.SetActive(false);

            if (sourceAudio != null && sonActivationPont != null)
                sourceAudio.PlayOneShot(sonActivationPont);

            pontActive = true;

            GameManagerUI.Instance.MettreAJourObjectif(prochainObjectif);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            joueurProche = true;
            if (GameManagerUI.Instance != null)
            {
                string texte = pontActive ? "[E] Relire l'indice" : "[E] Examiner la pierre runique";
                GameManagerUI.Instance.AfficherPrompt(true, texte);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            joueurProche = false;
            if (GameManagerUI.Instance != null)
            {
                GameManagerUI.Instance.AfficherPrompt(false);
                GameManagerUI.Instance.FermerPanneauIndice();
            }
        }
    }
}