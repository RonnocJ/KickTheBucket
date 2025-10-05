using UnityEngine;

public class Fan : MonoBehaviour
{
    [SerializeField] private bool oscillating;
    [SerializeField] private float blowForce;
    [SerializeField] private float oscSpeed;
    [SerializeField] private float minAngle;
    [SerializeField] private float maxAngle;
    [SerializeField] private AnimationCurve lerpCurve;
    private bool direction;
    private float timer;

    public Vector2 GetForceVector() => -transform.up * blowForce;

    void OnTriggerStay2D(Collider2D col)
    {
        if (col.CompareTag("Bucket") && col.TryGetComponent(out Rigidbody2D rb))
        {
            rb.AddForce(GetForceVector(), ForceMode2D.Force);
        }
    }

    void Update()
    {
        if (!oscillating) return;

        timer += Time.deltaTime * oscSpeed;
        float t = lerpCurve.Evaluate(timer);

        if (direction)
        {
            transform.localEulerAngles = Vector3.forward * Mathf.Lerp(minAngle, maxAngle, t);

            if (NormalizeAngle(transform.localEulerAngles.z) >= maxAngle)
            {
                direction = false;
                timer = 0;
            }
        }
        else
        {
            transform.localEulerAngles = Vector3.forward * Mathf.Lerp(maxAngle, minAngle, t);

            if (NormalizeAngle(transform.localEulerAngles.z) <= minAngle)
            {
                direction = true;
                timer = 0;
            }
        }
    }

    private float NormalizeAngle(float angle)
    {
        // Converts 0–360 to -180–180
        if (angle > 180f) angle -= 360f;
        return angle;
    }
}
