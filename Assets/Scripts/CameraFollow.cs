using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameManager gm;
    public Vector3 offset = new Vector3(0, 3, -12);

    void LateUpdate()
    {
        if (gm == null || gm.Active == null) return;
        Vector3 target = gm.Active.transform.position + offset;
        transform.position = Vector3.Lerp(transform.position, target, 5f * Time.deltaTime);
    }
}