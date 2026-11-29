using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EnigmeStatuesManager : MonoBehaviour
{
    [Header("Séquence attendue")]
    public List<string> ordreAttendu = new List<string> { "Hibou", "Loup", "Lion" };
    public bool enigmeDebloquee = false;

    [Header("Statues et Battants de la Porte")]
    public List<StatueInteractable> toutesLesStatues;
    public Transform battantGauche;
    public Transform battantDroit;
    public float angleOuverture = 90f;
    public float vitesseOuverture = 2f;

    [Header("HUD & Audio")]
    public TextMeshProUGUI texteObjectifHUD;
    public string nouvelObjectifApresResolution = "Objectif : franchir la porte ouverte et traverser le lac";
    public AudioSource sourceAudio;
    public AudioClip sonActivation;
    public AudioClip sonErreur;
    public AudioClip sonSuccesFinal;

    private int indexActuel = 0;
    private bool enigmeResolue = false;

    public bool EstResolue() => enigmeResolue;

public void TenterActivationStatue(StatueInteractable statue)
    {
        if (!enigmeDebloquee || enigmeResolue || statue.estActivee) return;

        if (statue.nomGardien == ordreAttendu[indexActuel])
        {
            statue.ActiverVisuel();
            indexActuel++;

            if (indexActuel >= ordreAttendu.Count)
            {
                ResoudreEnigme();
            }
            else if (sourceAudio != null && sonActivation != null)
            {
                sourceAudio.PlayOneShot(sonActivation);
            }
        }
        else
        {
            if (sourceAudio != null && sonErreur != null)
                sourceAudio.PlayOneShot(sonErreur);

            ReinitialiserEnigme();
        }
    }

    private void ReinitialiserEnigme()
    {
        indexActuel = 0;
        foreach (StatueInteractable s in toutesLesStatues)
            s.ReinitialiserVisuel();
    }

    private void ResoudreEnigme()
    {
        enigmeResolue = true;

        if (sourceAudio != null && sonSuccesFinal != null)
            sourceAudio.PlayOneShot(sonSuccesFinal);

        if (texteObjectifHUD != null)
            texteObjectifHUD.text = nouvelObjectifApresResolution;

        StartCoroutine(OuvrirPorteRoutine());
    }

    private IEnumerator OuvrirPorteRoutine()
    {
        Quaternion rotInitialeG = battantGauche != null ? battantGauche.localRotation : Quaternion.identity;
        Quaternion rotInitialeD = battantDroit != null ? battantDroit.localRotation : Quaternion.identity;

        Quaternion rotCibleG = rotInitialeG * Quaternion.Euler(0f, -angleOuverture, 0f);
        Quaternion rotCibleD = rotInitialeD * Quaternion.Euler(0f, angleOuverture, 0f);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * vitesseOuverture;
            if (battantGauche != null)
                battantGauche.localRotation = Quaternion.Slerp(rotInitialeG, rotCibleG, t);
            if (battantDroit != null)
                battantDroit.localRotation = Quaternion.Slerp(rotInitialeD, rotCibleD, t);
            yield return null;
        }
    }
}