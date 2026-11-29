using UnityEngine;

public class ZoneObjectifZone3 : MonoBehaviour
{
    [Header("Configuration")]
    public GameManagerUI gameManager;
    [TextArea] public string nouvelObjectif = "Objectif : battre le grand gobelin pour accéder au coffre";

    private bool dejaDeclenche = false;

    private void OnTriggerEnter(Collider other)
    {
        if (dejaDeclenche) return;

        if (other.CompareTag("Player"))
        {
            dejaDeclenche = true;
            if (gameManager != null)
            {
                gameManager.MettreAJourObjectif(nouvelObjectif);
            }
        }
    }
}