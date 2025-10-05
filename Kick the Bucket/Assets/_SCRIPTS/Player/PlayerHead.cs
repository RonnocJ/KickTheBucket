using System.Collections;
using UnityEngine;

public class PlayerHead : MonoBehaviour
{
    [SerializeField] private PlayerBalance[] balances;
    [SerializeField] private Sprite deadHead;
    [SerializeField] private SpriteRenderer spRen;
    [SerializeField] private ParticleSystem deadParticles;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Bucket"))
        {
            foreach (var b in balances)
            {
                b.alive = false;
            }

            spRen.sprite = deadHead;
            deadParticles.Play();
            StartCoroutine(NextLevel());
        }
    }

    private IEnumerator NextLevel()
    {
        yield return new WaitForSeconds(1f);

        GameSceneManager.root.levelIndex++;
        GameSceneManager.root.ReloadLevel();
    }
}