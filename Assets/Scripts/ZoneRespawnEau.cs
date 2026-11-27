using UnityEngine;
using TMPro;

public class ZoneRespawnEau : MonoBehaviour
{
    [Header("Option 1 : téléportation")]
    public Transform pointDeRespawn;

    public TextMeshProUGUI texteObjectifHUD;
    public string nouvelObjectif;

    [Header("Audio")]
    public AudioSource sourceAudio;
    public AudioClip sonEclaboussure;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (pointDeRespawn != null)
            {
                if (sourceAudio != null && sonEclaboussure != null)
                {
                    sourceAudio.PlayOneShot(sonEclaboussure);
                }

                CharacterController cc = other.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;

                other.transform.position = pointDeRespawn.position;
                other.transform.rotation = pointDeRespawn.rotation;

                if (cc != null) cc.enabled = true;
            }

            if (texteObjectifHUD != null && !string.IsNullOrEmpty(nouvelObjectif))
            {
                texteObjectifHUD.text = nouvelObjectif;
            }
        }
    }
}