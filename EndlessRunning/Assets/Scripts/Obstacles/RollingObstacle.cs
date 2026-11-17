using UnityEngine;

public class RollingObstacle : MonoBehaviour
{
    [Header("Chooce proper axis")]
    public float rotationSpeedx = 0;
    public float rotationSpeedy = 0;
    public float rotationSpeedz = 0;

    [Space(20)] public float baseMoveSpeed = 5;

    private void Update()
    {
        transform.Rotate(-rotationSpeedx * Time.deltaTime, -rotationSpeedy * Time.deltaTime, -rotationSpeedz * Time.deltaTime);

        transform.parent.transform.Translate(0, 0, -baseMoveSpeed * Time.deltaTime);
    }
}
