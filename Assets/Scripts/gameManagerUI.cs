using UnityEngine;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GameManagerUI : MonoBehaviour
{
    public static GameManagerUI Instance { get; private set; }

    [Header("Panneaux UI")]
    public GameObject panelCarteIntro;
    public TextMeshProUGUI textCarteIntro; // Nouveau champ pour écrire le texte d'intro
    
    public TextMeshProUGUI textObjectif;
    
    public GameObject panelPrompt;
    public TextMeshProUGUI textPrompt;
    
    public GameObject panelIndice;
    public TextMeshProUGUI textIndice;

    private bool carteOuverte = true;
    private bool indiceOuvert = false;
    
    // Verrou pour empêcher la fermeture à la frame exacte de l'ouverture
    private bool vientDEtreOuvert = false; 

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (panelCarteIntro) panelCarteIntro.SetActive(true);
        if (panelPrompt) panelPrompt.SetActive(false);
        if (panelIndice) panelIndice.SetActive(false);

        // 1. Écriture et formatage automatiques du texte d'intro (plus propre pour le joueur)
        if (textCarteIntro)
        {
            textCarteIntro.text = 
                "<b><size=32>CARTE DE L'ARRIÈRE-GRAND-PÈRE</size></b>\n\n" +
                "« Ceux qui cherchent les gemmes devront suivre les indices que la forêt leur donnera. »\n\n" +
                "<color=#FFD700><size=22>[Appuyez sur E ou Échap pour commencer]</size></color>";
        }

        MettreAJourObjectif("Objectif : suivez le sentier à travers la forêt.");
        Time.timeScale = 0f; // Pause du jeu
    }

    private void Update()
    {
        // 2. Si le panneau vient de s'ouvrir, on bloque la fermeture sur cette frame
        if (vientDEtreOuvert)
        {
            vientDEtreOuvert = false;
            return; 
        }

        if (carteOuverte && EstToucheActionPressee())
        {
            FermerCarteIntro();
        }
        
        else if (indiceOuvert && EstToucheActionPressee())
        {
            FermerPanneauIndice();
        }
    }

    private bool EstToucheActionPressee()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
            return Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame;
        return false;
#else
        return Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    public void FermerCarteIntro()
    {
        carteOuverte = false;
        if (panelCarteIntro) panelCarteIntro.SetActive(false);
        Time.timeScale = 1f; // Reprise du jeu
    }

    public void MettreAJourObjectif(string nouvelObjectif)
    {
        if (textObjectif) textObjectif.text = nouvelObjectif;
    }

    public void AfficherPrompt(bool etat, string message = "[E] Examiner")
    {
        if (panelPrompt) panelPrompt.SetActive(etat);
        if (textPrompt) textPrompt.text = message;
    }

    public void AfficherIndice(string message)
    {
        if (panelIndice == null || textIndice == null) return;
        
        // 3. Formatage propre du message d'indice avec consigne jaune en bas
        textIndice.text = message + "\n\n<color=#FFD700><size=20>[Appuyez sur E ou Échap pour fermer]</size></color>";
        
        panelIndice.SetActive(true);
        if (panelPrompt) panelPrompt.SetActive(false);
        
        indiceOuvert = true;
        vientDEtreOuvert = true; // Active le verrou d'anti-fermeture instantanée
    }

    public void FermerPanneauIndice()
    {
        indiceOuvert = false;
        if (panelIndice) panelIndice.SetActive(false);
    }

    public bool EstEnLectureUI()
    {
        return carteOuverte || indiceOuvert;
    }
}