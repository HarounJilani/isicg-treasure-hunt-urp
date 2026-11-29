using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Transform pointDeRespawn; 
    public bool soignerJoueur = true;
    private bool dejaActive = false;
    private void OnTriggerEnter(Collider other)
    {
        if (dejaActive) return;

        if (other.CompareTag("Player"))
        {
            SanteJoueur sante = other.GetComponent<SanteJoueur>();
            if (sante != null)
            {
                sante.pointRespawn = (pointDeRespawn != null) ? pointDeRespawn : transform;

                if (soignerJoueur)
                {
                    sante.hpActuels = sante.hpMax;
                    sante.SubirDegats(0f); // Rafraîchit la barre de vie
                }

                dejaActive = true;
            }
        }
    }
}