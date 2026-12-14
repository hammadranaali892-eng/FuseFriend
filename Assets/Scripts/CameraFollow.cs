using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameManager gm;
    public Vector3 offset = new Vector3(0, 3, -12);

    float shakeTime, shakePower;
    Vector3 basePos;

    public void Shake(float power, float time)
    {
        shakePower = power;
        shakeTime = time;
    }

    void LateUpdate()
    {
        if (gm == null || gm.Active == null) return;

        Vector3 target = gm.Active.transform.position + offset;
        basePos = Vector3.Lerp(basePos == Vector3.zero ? target : basePos, target, 5f * Time.deltaTime);

        Vector3 shake = Vector3.zero;
        if (shakeTime > 0f)
        {
            shakeTime -= Time.deltaTime;
            shake = Random.insideUnitSphere * shakePower * Mathf.Clamp01(shakeTime * 2f);
        }
        transform.position = basePos + shake;
    }
}