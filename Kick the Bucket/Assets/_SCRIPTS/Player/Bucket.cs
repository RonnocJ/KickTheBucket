using UnityEngine;

public class Bucket : MonoBehaviour
{
    [SerializeField] private float impactThreshold;
    [SerializeField] private GameObject impactEffect;
    [SerializeField] private AudioSource bucket;
    [SerializeField] private AudioClip[] impacts;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.relativeVelocity.magnitude > impactThreshold)
        {
            var obj = Instantiate(impactEffect, transform.position, Quaternion.identity);
            Destroy(obj, 1f);
        }

        if (collision.relativeVelocity.magnitude > 0.25f * impactThreshold)
        {
            bucket.clip = impacts[Random.Range(0, impacts.Length)];
            bucket.volume = Mathf.Min(1, collision.relativeVelocity.magnitude / impactThreshold);
            bucket.Play();
        }
    }
}