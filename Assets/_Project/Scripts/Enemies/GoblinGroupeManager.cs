using UnityEngine;

public class GoblinGroupeManager : MonoBehaviour
{
    [Header("Paramètres du Groupe")]
    public GoblinCourage[] gobelins;      // les 4 gobelins de la zone
    public int seuilFuiteTotale = 2;      // le nombre de gobelins à effrayer pour déclencher la panique

    [Header("Récompense")]
    public GameObject coffreTresor;       // le coffre à débloquer

    private bool paniqueGeneraleDeclenchee = false;

    private void Update()
    {
        if (paniqueGeneraleDeclenchee) return;

        int gobelinsEnFuite = 0;
        foreach (GoblinCourage gob in gobelins)
        {
            if (gob != null && gob.courage <= 0f)
            {
                gobelinsEnFuite++;
            }
        }

        // si le nombre est atteint, on déclenche la panique pour les autres
        if (gobelinsEnFuite >= seuilFuiteTotale)
        {
            DeclencherPaniqueGenerale();
        }
    }

    private void DeclencherPaniqueGenerale()
    {
        paniqueGeneraleDeclenchee = true;

        // on force la fuite des gobelins qui ont encore du courage
        foreach (GoblinCourage gob in gobelins)
        {
            if (gob != null && gob.courage > 0f)
            {
                gob.DeclencherFuite();
            }
        }

        if (coffreTresor != null)
        {
            InteractionCoffre scriptCoffre = coffreTresor.GetComponent<InteractionCoffre>();
            if (scriptCoffre != null) 
            {
                scriptCoffre.estVerrouille = false;
                coffreTresor.GetComponent<Animator>().SetBool("bounce", true);
            }
        }
    }
}