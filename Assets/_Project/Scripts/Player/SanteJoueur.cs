using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class SanteJoueur : MonoBehaviour
{
    [Header("Paramètres de vie")]
    public float hpMax = 100f;
    public float hpActuels;

    [Header("Interface HUD")]
    public Image barreDeVieFill;         
    public TextMeshProUGUI texteHP;      

    [Header("Respawn")]
    public Transform pointRespawn;       

    private CharacterController controller;

    private void Start()
    {
    if (barreDeVieFill != null)
    {
        barreDeVieFill.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
    }

    hpActuels = hpMax;
    controller = GetComponent<CharacterController>();
    MettreAJourUI();
    }

    public void SubirDegats(float montant)
    {
        if (hpActuels <= 0f) return;

        hpActuels -= montant;
        hpActuels = Mathf.Clamp(hpActuels, 0f, hpMax);
        MettreAJourUI();

        if (hpActuels <= 0f)
        {
            Mourir();
        }
    }

    private void MettreAJourUI()
    {
        if (barreDeVieFill != null)
        {
            barreDeVieFill.fillAmount = hpActuels / hpMax;
        }

        if (texteHP != null)
        {
            texteHP.text = Mathf.CeilToInt(hpActuels) + " / " + Mathf.CeilToInt(hpMax);
        }
    }

    private void Mourir()
    {
        if (pointRespawn != null)
        {
            // Désactivation temporaire du CharacterController obligatoire pour téléporter
            if (controller != null) controller.enabled = false;
            transform.position = pointRespawn.position;
            if (controller != null) controller.enabled = true;

            hpActuels = hpMax;
            MettreAJourUI();
        }
        else
        {
            // Recharge la scène depuis le début si aucun point de respawn n'est assigné
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

}