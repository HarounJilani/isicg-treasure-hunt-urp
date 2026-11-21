using UnityEngine;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class StatueInteractable : MonoBehaviour
{
    [Header("Identité de la statue")]
    public string nomGardien = "Hibou";
    public float distanceInteraction = 5f;

    [Header("Références")]
    public EnigmeStatuesManager manager;
    public GameObject effetLumineux;

    [Header("UI Partagée")]
    public GameObject panelInteraction;
    public TextMeshProUGUI texteInteractionUI;

    [HideInInspector]
    public bool estActivee = false;

    private Transform joueur;
    private bool promptAffiche = false;
    private static StatueInteractable statueActiveUI = null;

    private void Start()
    {
        GameObject objJoueur = GameObject.FindGameObjectWithTag("Player");
        if (objJoueur != null) joueur = objJoueur.transform;

        if (effetLumineux != null) effetLumineux.SetActive(false);
    }

    private void Update()
    {
        if (joueur == null || manager == null) return;

        if (!manager.enigmeDebloquee || manager.EstResolue() || estActivee)
        {
            MasquerPrompt();
            return;
        }

        float distance = Vector3.Distance(transform.position, joueur.position);

        if (distance <= distanceInteraction)
        {
            if (statueActiveUI == null || statueActiveUI == this)
            {
                statueActiveUI = this;
                if (panelInteraction != null)
                {
                    if (texteInteractionUI != null)
                        texteInteractionUI.text = "Appuyer sur [E] pour éveiller le " + nomGardien;

                    panelInteraction.SetActive(true);
                    promptAffiche = true;
                }
            }

            if (statueActiveUI == this && ToucheInteractionPressee())
            {
                MasquerPrompt();
                manager.TenterActivationStatue(this);
            }
        }
        else
        {
            MasquerPrompt();
        }
    }

    private void MasquerPrompt()
    {
        if (promptAffiche)
        {
            if (statueActiveUI == this)
            {
                if (panelInteraction != null) panelInteraction.SetActive(false);
                statueActiveUI = null;
            }
            promptAffiche = false;
        }
    }

    public void ActiverVisuel()
    {
        estActivee = true;
        if (effetLumineux != null) effetLumineux.SetActive(true);
    }

    public void ReinitialiserVisuel()
    {
        estActivee = false;
        if (effetLumineux != null) effetLumineux.SetActive(false);
    }

    private bool ToucheInteractionPressee()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
#endif
    }
}