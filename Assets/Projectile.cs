using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float vitesse = 8f;
    public float dureeVie = 5f;

    void Start()
    {
        Destroy(gameObject, dureeVie);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * vitesse * Time.deltaTime);
    }
}