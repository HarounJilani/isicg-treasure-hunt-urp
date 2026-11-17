using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerAttaque : MonoBehaviour
{
    [Header("Paramètres Physiques")]
    public float porteeRayon = 2.5f;
    public float forceRecul = 5f;
    public float degatsCourage = 35f;
    public float delaiCooldown = 0.6f;

    [Header("Composants Audio")]
    public AudioSource sourceAudio;
    public AudioClip sonAttaque;

    private Animator animator;
    private float tempsProchainCoup = 0f;

    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (Time.time >= tempsProchainCoup && CommandeAttaqueActivee())
        {
            tempsProchainCoup = Time.time + delaiCooldown;
            ExecuterAttaque();
        }
    }

    private bool CommandeAttaqueActivee()
    {
#if ENABLE_INPUT_SYSTEM
        bool clic = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool toucheF = Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
        return clic || toucheF;
#else
        return Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F);
#endif
    }

    private void ExecuterAttaque()
    {
        // 1. Déclenchement visuel et sonore
        if (animator != null) animator.SetTrigger("Attack");
        if (sourceAudio != null && sonAttaque != null) sourceAudio.PlayOneShot(sonAttaque);

        // 2. Définition du centre de la zone d'impact (décalé vers l'avant du joueur)
        Vector3 centreDetection = transform.position + transform.forward * 1.2f + Vector3.up * 1f;
        
        // 3. Détection de tous les colliders présents dans le rayon
        Collider[] objetsTouches = Physics.OverlapSphere(centreDetection, porteeRayon);

        foreach (Collider col in objetsTouches)
        {
            GoblinCourage gobelin = col.GetComponentInParent<GoblinCourage>();
            
            // 4. Application des effets si la cible est un gobelin
            if (gobelin != null)
            {
                Vector3 vecteurDirection = gobelin.transform.position - transform.position;
                vecteurDirection.y = 0f; 
                vecteurDirection.Normalize();

                gobelin.SubirCoupEtRecul(degatsCourage, vecteurDirection * forceRecul);
            }
        }
    }

    // Affiche la zone d'attaque dans l'éditeur (Scene) pour faciliter le réglage de la portée
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 centreDetection = transform.position + transform.forward * 1.2f + Vector3.up * 1f;
        Gizmos.DrawWireSphere(centreDetection, porteeRayon);
    }
}