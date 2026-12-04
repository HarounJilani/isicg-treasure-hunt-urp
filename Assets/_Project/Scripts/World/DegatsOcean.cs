using UnityEngine;

public class DegatsOcean : MonoBehaviour
{
    public float degatsParSeconde = 50f;
    public bool desactiverDegats = false; // on la passe à true sur le lac (zone 3)

    private void OnTriggerStay(Collider other)
    {
        if (desactiverDegats) return; // on coupe complètement DegatsOcean si on est sur le lac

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