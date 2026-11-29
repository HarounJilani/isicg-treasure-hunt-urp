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
        // on bloque l'attaque tant qu'un menu, la pause ou une lettre est ouvert
        if (GameManagerUI.Instance != null && GameManagerUI.Instance.EstEnLectureUI())
            return;

        if (Time.time >= tempsProchainCoup && CommandeAttaqueActivee())
        {
            tempsProchainCoup = Time.time + delaiCooldown;
            ExecuterAttaque();
        }
    }

    private bool CommandeAttaqueActivee()
    {
    #if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
    #else
        return Input.GetKeyDown(KeyCode.F);
    #endif
    }

    private void ExecuterAttaque()
    {
     
        if (animator != null) animator.SetTrigger("Attack");
        if (sourceAudio != null && sonAttaque != null) sourceAudio.PlayOneShot(sonAttaque);

        Vector3 centreDetection = transform.position + transform.forward * 1.2f + Vector3.up * 1f;
        
        Collider[] objetsTouches = Physics.OverlapSphere(centreDetection, porteeRayon);

        foreach (Collider col in objetsTouches)
        {
            GoblinCourage gobelin = col.GetComponentInParent<GoblinCourage>();
            
            if (gobelin != null)
            {
                Vector3 vecteurDirection = gobelin.transform.position - transform.position;
                vecteurDirection.y = 0f; 
                vecteurDirection.Normalize();

                gobelin.SubirCoupEtRecul(degatsCourage, vecteurDirection * forceRecul);
            }
        }
    }

}