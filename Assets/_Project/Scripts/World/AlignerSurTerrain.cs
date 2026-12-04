using UnityEngine;

public class AlignerSurTerrain : MonoBehaviour
{
    public float decalageY = -0.3f;

    void PlaquerAuSol()
    {
        Terrain terrain = Terrain.activeTerrain;
        if (terrain == null) return;

        foreach (Transform enfant in transform)
        {
            Vector3 pos = enfant.position;
            pos.y = terrain.SampleHeight(pos) + terrain.transform.position.y + decalageY;
            enfant.position = pos;
        }
    }
}