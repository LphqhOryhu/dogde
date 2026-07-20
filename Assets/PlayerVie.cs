using UnityEngine;

public class PlayerVie : MonoBehaviour
{
    public int vieMax = 100;
    public int vieActuelle;

    void Start()
    {
        vieActuelle = vieMax;
    }

    void OnTriggerEnter(Collider autre)
    {
        if (autre.CompareTag("Projectile"))
        {
            vieActuelle = vieActuelle - 10;
            Debug.Log("Touché ! Vie restante : " + vieActuelle);

            Destroy(autre.gameObject);

            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.SubirCoup();
            }

            if (vieActuelle <= 0)
            {
                Debug.Log("Game Over");

                if (GameOverManager.instance != null)
                {
                    GameOverManager.instance.AfficherGameOver();
                }
            }
        }
    }
}