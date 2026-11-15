using UnityEngine;

public class MurMagique : MonoBehaviour
{
    [TextArea(2, 4)]
    public string messageBlocage =
        "Une barrière magique bloque le passage et les eaux en contrebas sont mortelles.\n" +
        "Résolvez d'abord l'énigme de la pierre runique à proximité.";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && GameManagerUI.Instance != null)
        {
            GameManagerUI.Instance.AfficherIndice(messageBlocage);

        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && GameManagerUI.Instance != null)
        {
            GameManagerUI.Instance.FermerPanneauIndice();
        }
    }
}