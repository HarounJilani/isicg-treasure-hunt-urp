using UnityEngine;

public class GoblinGroupeManager : MonoBehaviour
{
    [Header("Paramètres du Groupe")]
    public GoblinCourage[] gobelins;      // Les 4 gobelins de la zone
    public int seuilFuiteTotale = 2;      // Nombre de gobelins à effrayer pour déclencher la panique

    [Header("Récompense")]
    public GameObject coffreTresor;       // Le coffre à débloquer

    private bool paniqueGeneraleDeclenchee = false;

    private void Update()
    {
        // Ne s'exécute plus si la panique a déjà eu lieu
        if (paniqueGeneraleDeclenchee) return;

        // Compte combien de gobelins sont actuellement en fuite
        int gobelinsEnFuite = 0;
        foreach (GoblinCourage gob in gobelins)
        {
            if (gob != null && gob.courage <= 0f)
            {
                gobelinsEnFuite++;
            }
        }

        // Si le quota est atteint, on déclenche la panique pour les autres
        if (gobelinsEnFuite >= seuilFuiteTotale)
        {
            DeclencherPaniqueGenerale();
        }
    }

    private void DeclencherPaniqueGenerale()
    {
        paniqueGeneraleDeclenchee = true;

        // Force la fuite des gobelins qui ont encore du courage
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
            Debug.Log("La zone est sécurisée ! Le coffre est maintenant accessible.");
        }
    }
}