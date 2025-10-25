using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 1.5f, -4f);
    public float smoothTime = 0.12f;
    public float rotationSmooth = 10f;

    Vector3 currentVelocity;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPos = target.position + target.TransformDirection(offset);
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref currentVelocity, smoothTime);

        // Opcional: suavizar rotación para mirar al objetivo (o mantener una rotación concreta)
        Quaternion desiredRot = Quaternion.LookRotation(target.position - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, rotationSmooth * Time.deltaTime);
    }

    public void SetTarget(Transform t)
    {
        target = t;
        if (t != null)
        {
            offset = transform.position - t.position;
        }
    }
}
