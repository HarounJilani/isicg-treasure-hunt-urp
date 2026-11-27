using System.Collections;
using UnityEngine;

public class RocherInstable : MonoBehaviour
{
    public float delaiAvantDisparition = 1.2f;
    public float delaiAvantReapparition = 3.0f;
    public AudioClip sonCraquement;

    private MeshRenderer meshRenderer;
    private Collider[] colliders;
    private bool enCours = false;

    void Awake()
    {
        meshRenderer = GetComponentInChildren<MeshRenderer>();
        colliders = GetComponents<Collider>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!enCours && other.CompareTag("Player"))
        {
            StartCoroutine(CycleDisparition());
        }
    }

    IEnumerator CycleDisparition()
    {
        enCours = true;

        if (sonCraquement != null)
        {
            AudioSource.PlayClipAtPoint(sonCraquement, transform.position);
        }

        float tempsEcoule = 0f;
        while (tempsEcoule < delaiAvantDisparition)
        {
            meshRenderer.enabled = !meshRenderer.enabled;
            yield return new WaitForSeconds(0.15f);
            tempsEcoule += 0.15f;
        }

        // Disparition complète
        meshRenderer.enabled = false;
        foreach (Collider col in colliders) col.enabled = false;

        yield return new WaitForSeconds(delaiAvantReapparition);

        // Réapparition
        meshRenderer.enabled = true;
        foreach (Collider col in colliders) col.enabled = true;
        enCours = false;
    }
}