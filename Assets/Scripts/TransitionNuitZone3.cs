using System.Collections;
using UnityEngine;

public class TransitionNuitZone3 : MonoBehaviour
{
    [Header("Déclenchement")]
    public Transform centreZone3;          
    public float rayonDeclenchement = 22f; 
    public float dureeTransition = 3f;

    [Header("Lever du soleil après ouverture du coffre")]
    public InteractionCoffre coffreFinal;  
    public float delaiAvantLeverSoleil = 2f;
    public float dureeLeverSoleil = 4f;      

    [Header("Lumières de la scène")]
    public Light lumiereDirectionnelle;    
    public Light[] lumieresLanternes;      

    [Header("Réglages Nuit")]
    public Color couleurLune = new Color(0.25f, 0.35f, 0.65f);
    public float intensiteLune = 0.2f;
    public float intensiteAmbianteNuit = 0.2f;
    public Color couleurBrouillardNuit = new Color(0.05f, 0.07f, 0.15f);
    public float intensiteLanternes = 3.5f;
    public float expositionCielNuit = 0.25f;

    private Transform joueur;
    private bool transitionLancee = false;
    private bool leverSoleilLance = false;

    private Color couleurJourInitiale = Color.white;
    private float intensiteJourInitiale = 1f;
    private float ambianteIntensiteInitiale = 1f;
    private Color brouillardJourInitial;
    private float expositionInitiale = 1f;
    private Material skyboxSauvegardee;

    private void Start()
    {
        GameObject objJoueur = GameObject.FindGameObjectWithTag("Player");
        if (objJoueur != null) joueur = objJoueur.transform;

        if (lumiereDirectionnelle != null)
        {
            couleurJourInitiale = lumiereDirectionnelle.color;
            intensiteJourInitiale = lumiereDirectionnelle.intensity;
        }
        ambianteIntensiteInitiale = RenderSettings.ambientIntensity;
        brouillardJourInitial = RenderSettings.fogColor;

        skyboxSauvegardee = RenderSettings.skybox;
        if (skyboxSauvegardee != null && skyboxSauvegardee.HasProperty("_Exposure"))
        {
            expositionInitiale = skyboxSauvegardee.GetFloat("_Exposure");
        }

        foreach (Light lanterne in lumieresLanternes)
        {
            if (lanterne != null)
            {
                lanterne.intensity = 0f;
                lanterne.enabled = false;
            }
        }
    }

    private void Update()
    {
        // 1. Passage en nuit à l'entrée de la Zone 3
        if (!transitionLancee && joueur != null && centreZone3 != null)
        {
            if (Vector3.Distance(joueur.position, centreZone3.position) <= rayonDeclenchement)
            {
                transitionLancee = true;
                StartCoroutine(PasserEnNuit());
            }
        }

        // 2. Retour au jour quelques secondes après l'ouverture du coffre final
        if (transitionLancee && !leverSoleilLance && coffreFinal != null && coffreFinal.estOuvert)
        {
            leverSoleilLance = true;
            StartCoroutine(PasserAuLeverDuSoleil());
        }
    }

    private IEnumerator PasserEnNuit()
    {
        foreach (Light lanterne in lumieresLanternes)
        {
            if (lanterne != null) lanterne.enabled = true;
        }

        float temps = 0f;
        while (temps < dureeTransition)
        {
            // Arrête la transition nuit si le joueur ouvre le coffre très vite
            if (leverSoleilLance) yield break;

            temps += Time.deltaTime;
            float t = Mathf.Clamp01(temps / dureeTransition);

            if (lumiereDirectionnelle != null)
            {
                lumiereDirectionnelle.color = Color.Lerp(couleurJourInitiale, couleurLune, t);
                lumiereDirectionnelle.intensity = Mathf.Lerp(intensiteJourInitiale, intensiteLune, t);
            }

            RenderSettings.ambientIntensity = Mathf.Lerp(ambianteIntensiteInitiale, intensiteAmbianteNuit, t);
            RenderSettings.fogColor = Color.Lerp(brouillardJourInitial, couleurBrouillardNuit, t);

            if (skyboxSauvegardee != null && skyboxSauvegardee.HasProperty("_Exposure"))
            {
                skyboxSauvegardee.SetFloat("_Exposure", Mathf.Lerp(expositionInitiale, expositionCielNuit, t));
            }

            foreach (Light lanterne in lumieresLanternes)
            {
                if (lanterne != null) lanterne.intensity = Mathf.Lerp(0f, intensiteLanternes, t);
            }

            yield return null;
        }
    }

    private IEnumerator PasserAuLeverDuSoleil()
    {
        yield return new WaitForSeconds(delaiAvantLeverSoleil);

        Color couleurActuelle = lumiereDirectionnelle != null ? lumiereDirectionnelle.color : couleurLune;
        float intensiteActuelle = lumiereDirectionnelle != null ? lumiereDirectionnelle.intensity : intensiteLune;
        float ambianteActuelle = RenderSettings.ambientIntensity;
        Color brouillardActuel = RenderSettings.fogColor;
        float expositionActuelle = (skyboxSauvegardee != null && skyboxSauvegardee.HasProperty("_Exposure"))
            ? skyboxSauvegardee.GetFloat("_Exposure") : expositionCielNuit;

        float[] intensitesLanternesActuelles = new float[lumieresLanternes.Length];
        for (int i = 0; i < lumieresLanternes.Length; i++)
        {
            intensitesLanternesActuelles[i] = lumieresLanternes[i] != null ? lumieresLanternes[i].intensity : 0f;
        }

        float temps = 0f;
        while (temps < dureeLeverSoleil)
        {
            temps += Time.deltaTime;
            float t = Mathf.Clamp01(temps / dureeLeverSoleil);

            if (lumiereDirectionnelle != null)
            {
                lumiereDirectionnelle.color = Color.Lerp(couleurActuelle, couleurJourInitiale, t);
                lumiereDirectionnelle.intensity = Mathf.Lerp(intensiteActuelle, intensiteJourInitiale, t);
            }

            RenderSettings.ambientIntensity = Mathf.Lerp(ambianteActuelle, ambianteIntensiteInitiale, t);
            RenderSettings.fogColor = Color.Lerp(brouillardActuel, brouillardJourInitial, t);

            if (skyboxSauvegardee != null && skyboxSauvegardee.HasProperty("_Exposure"))
            {
                skyboxSauvegardee.SetFloat("_Exposure", Mathf.Lerp(expositionActuelle, expositionInitiale, t));
            }

            for (int i = 0; i < lumieresLanternes.Length; i++)
            {
                if (lumieresLanternes[i] != null)
                {
                    lumieresLanternes[i].intensity = Mathf.Lerp(intensitesLanternesActuelles[i], 0f, t);
                }
            }

            yield return null;
        }

        foreach (Light lanterne in lumieresLanternes)
        {
            if (lanterne != null) lanterne.enabled = false;
        }
    }

    private void OnDisable()
    {
        if (skyboxSauvegardee != null && skyboxSauvegardee.HasProperty("_Exposure"))
        {
            skyboxSauvegardee.SetFloat("_Exposure", expositionInitiale);
        }
    }
}