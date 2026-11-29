using UnityEngine;

public class DegatsOcean : MonoBehaviour
{
    public float degatsParSeconde = 50f;
    public bool desactiverDegats = false; // passe à true sur le lac

    private void OnTriggerStay(Collider other)
    {
        if (desactiverDegats) return; // Coupe complètement DegatsOcean si on est sur le lac

        if (other.CompareTag("Player"))
        {
            SanteJoueur sante = other.GetComponent<SanteJoueur>();
            if (sante != null)
            {
                sante.SubirDegats(degatsParSeconde * Time.deltaTime);
            }
        }
    }
}