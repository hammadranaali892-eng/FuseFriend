using UnityEngine;

public class Water : MonoBehaviour
{
    GameManager gm;
    Collider zone;

    void Start()
    {
        gm = FindFirstObjectByType<GameManager>();
        zone = GetComponent<Collider>();
    }

    void Update()
    {
        if (!gm.FuseLit) return;
        if (!gm.big.gameObject.activeInHierarchy) return;

        if (gm.big.GetComponent<Collider>().bounds.Intersects(zone.bounds))
            gm.Extinguish();
    }
}