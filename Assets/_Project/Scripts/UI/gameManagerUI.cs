using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GameManagerUI : MonoBehaviour
{
    public static GameManagerUI Instance { get; private set; }

    [Header("Joueur & Caméra")]
    public MonoBehaviour scriptControleurJoueur;
    [Header("Boucle de Jeu")]
    public GameObject panelAccueil;
    public GameObject panelPause;
    public GameObject panelVictoire;
    public GameObject hudJeu; // conteneur de la barre de vie, objectifs et chrono
    public GameObject panelControles;

    [Header("Chronomètre & Difficulté")]
    public TextMeshProUGUI textChronoHUD;
    public TextMeshProUGUI textTempsFinal;
    public TextMeshProUGUI textDifficulteActuelle;

    [Header("Panneaux Narratifs (Existants)")]
    public GameObject panelCarteIntro;
    public TextMeshProUGUI textCarteIntro;
    public TextMeshProUGUI textObjectif;
    public GameObject panelPrompt;
    public TextMeshProUGUI textPrompt;
    public GameObject panelIndice;
    public TextMeshProUGUI textIndice;

    [Header("Audio")]
    public AudioSource sourceAudio;
    public AudioClip sonVictoire;

    // états de l'interface
    private bool menuAccueilOuvert = true;
    private bool carteOuverte = false;
    private bool indiceOuvert = false;
    private bool estEnPause = false;
    private bool partieTerminee = false;
    private bool vientDEtreOuvert = false;

    private float tempsEcoule = 0f;
    private float multiplicateurDegats = 1f;          // 0.6 = Facile, 1.0 = Normal, 1.5 = Difficile
    private float multiplicateurVitesse = 1f;         // 1.0 = Facile, 1.15 = Normal, 1.3 = Difficile
    private float multiplicateurCooldownAttaque = 1f; // 1.0 = Facile, 0.85 = Normal, 0.7 = Difficile

    [HideInInspector] public bool estLettreFinale = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (sourceAudio == null) sourceAudio = GetComponent<AudioSource>();
        
        if (panelAccueil) panelAccueil.SetActive(true);
        if (panelCarteIntro) panelCarteIntro.SetActive(false);
        if (panelPause) panelPause.SetActive(false);
        if (panelVictoire) panelVictoire.SetActive(false);
        if (panelPrompt) panelPrompt.SetActive(false);
        if (panelIndice) panelIndice.SetActive(false);
        if (hudJeu) hudJeu.SetActive(false);

        if (textCarteIntro)
        {
            textCarteIntro.text =
                "<b><size=32>CARTE DE L'ARRIÈRE-GRAND-PÈRE</size></b>\n\n" +
                "« Ceux qui cherchent les gemmes devront suivre les indices que la forêt leur donnera. »\n\n" +
                "<color=#FFD700>Appuyez sur échap pour commencer</color>";
        }

        MettreAJourObjectif("Objectif : suivez le sentier à travers la forêt.");
        ChoisirDifficulteNormal();

        Time.timeScale = 0f;
        AfficherCurseur(true);
    }

    private void Update()
    {
        if (vientDEtreOuvert)
        {
            vientDEtreOuvert = false;
            return;
        }

        // 1 : gestion des panneaux narratifs
        if (carteOuverte && EstToucheEchapPressee())
        {
            FermerCarteIntro();
            return;
        }

        if (indiceOuvert && EstToucheEchapPressee())
        {
            FermerPanneauIndice();
            return;
        }

        if (panelControles != null && panelControles.activeSelf && EstToucheEchapPressee())
        {
            panelControles.SetActive(false);
            return;
        }
        
        // 2 : la gestion de la pause 
        bool victoireAffichee = panelVictoire != null && panelVictoire.activeSelf;
        if (!menuAccueilOuvert && !victoireAffichee && EstToucheEchapPressee())
        {
            if (estEnPause) ReprendrePartie();
            else MettreEnPause();
        }

        // 3 : la mise à jour du chronometre uniquement quand le jeu tourne
        if (!EstEnLectureUI() && !partieTerminee)
        {
            tempsEcoule += Time.deltaTime;
            if (textChronoHUD) textChronoHUD.text = FormaterTemps(tempsEcoule);
        }
    }

    // --- GESTION DES ENTREES -----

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

    private bool EstToucheEchapPressee()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    public void ConsommerToucheEchap()
    {
        vientDEtreOuvert = true; 
    }

    // --- DIFFICULT ----

    public void ChoisirDifficulteFacile()
    {
        multiplicateurDegats = 0.6f;
        multiplicateurVitesse = 1f;
        multiplicateurCooldownAttaque = 1f;
        if (textDifficulteActuelle) textDifficulteActuelle.text = "Difficulté : Facile";
    }

    public void ChoisirDifficulteNormal()
    {
        multiplicateurDegats = 1f;
        multiplicateurVitesse = 1.15f;
        multiplicateurCooldownAttaque = 0.85f;
        if (textDifficulteActuelle) textDifficulteActuelle.text = "Difficulté : Normal";
    }

    public void ChoisirDifficulteDifficile()
    {
        multiplicateurDegats = 1.5f;
        multiplicateurVitesse = 1.3f;
        multiplicateurCooldownAttaque = 0.7f;
        if (textDifficulteActuelle) textDifficulteActuelle.text = "Difficulté : Difficile";
    }

    private void AppliquerDifficulteAuxGobelins()
    {
        GoblinCourage[] gobelins = FindObjectsOfType<GoblinCourage>();
        foreach (GoblinCourage gobelin in gobelins)
        {
            gobelin.AppliquerDifficulte(multiplicateurDegats, multiplicateurVitesse, multiplicateurCooldownAttaque);
        }
    }

    // --- BOUCLE DE JEU --

    public void LancerPartie()
    {
        AppliquerDifficulteAuxGobelins();
        menuAccueilOuvert = false;
        if (panelAccueil) panelAccueil.SetActive(false);    

        carteOuverte = true;
        vientDEtreOuvert = true;
        if (panelCarteIntro) panelCarteIntro.SetActive(true);
    }

    public void FermerCarteIntro()
    {
        carteOuverte = false;
        if (panelCarteIntro) panelCarteIntro.SetActive(false);
        if (hudJeu) hudJeu.SetActive(true);

        tempsEcoule = 0f;
        Time.timeScale = 1f;
        AfficherCurseur(false);
    }

    public void MettreEnPause()
    {
        estEnPause = true;
        Time.timeScale = 0f;
        if (panelPause) panelPause.SetActive(true);
        AfficherCurseur(true);
    }

    public void ReprendrePartie()
    {
        estEnPause = false;
        Time.timeScale = 1f;
        if (panelPause) panelPause.SetActive(false);
        AfficherCurseur(false);
    }

    public void DeclencherVictoire()
    {
        if (partieTerminee) return;

        if (sourceAudio != null && sonVictoire != null)
        {
            sourceAudio.PlayOneShot(sonVictoire);
        }

        partieTerminee = true;
        Time.timeScale = 0f;

        if (hudJeu) hudJeu.SetActive(false);
        if (panelPrompt) panelPrompt.SetActive(false);
        if (panelVictoire) panelVictoire.SetActive(true);
        if (textTempsFinal) textTempsFinal.text = "Temps final : " + FormaterTemps(tempsEcoule);

        AfficherCurseur(true);
    }

    public void ContinuerExploration()
    {
        if (panelVictoire) panelVictoire.SetActive(false);
        if (hudJeu) hudJeu.SetActive(true);

        if (textChronoHUD)
        {
            if (textChronoHUD.transform.parent != null && textChronoHUD.transform.parent.gameObject != hudJeu)
                textChronoHUD.transform.parent.gameObject.SetActive(false);
            else
                textChronoHUD.gameObject.SetActive(false);
        }

        Time.timeScale = 1f;
        AfficherCurseur(false);
    }

    public void RecommencerPartie()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitterJeu()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // --- PANNEAUX NARRATIFS & HUD ---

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

        textIndice.text = message + "\n\n<color=#FFD700>Appuyez sur échap pour fermer</color>";
        panelIndice.SetActive(true);
        if (panelPrompt) panelPrompt.SetActive(false);

        indiceOuvert = true;
        vientDEtreOuvert = true;
    }

    public void FermerPanneauIndice()
    {
        indiceOuvert = false;
        if (panelIndice) panelIndice.SetActive(false);
    }

    public bool EstEnLectureUI()
    {
        bool victoireAffichee = panelVictoire != null && panelVictoire.activeSelf;
        return menuAccueilOuvert || carteOuverte || indiceOuvert || estEnPause || victoireAffichee;
    }

    // --- UTILITAIRES ---

    private void AfficherCurseur(bool visible)
    {
        Cursor.visible = visible;
        Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;

        if (scriptControleurJoueur != null)
        {
            scriptControleurJoueur.enabled = !visible;
        }
    }

    private string FormaterTemps(float tempsEnSecondes)
    {
        int minutes = Mathf.FloorToInt(tempsEnSecondes / 60f);
        int secondes = Mathf.FloorToInt(tempsEnSecondes % 60f);
        return string.Format("{0:00}:{1:00}", minutes, secondes);
    }
}
