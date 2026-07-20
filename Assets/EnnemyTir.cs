using UnityEngine;

public class EnemyTir : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform cible;
    public float intervalle = 1.5f;

    void Start()
    {
        InvokeRepeating("Tirer", 1f, intervalle);
    }

    void Tirer()
    {
        if (cible == null) return;

        Vector3 direction = cible.position - transform.position;
        Quaternion rotation = Quaternion.LookRotation(direction);

        Instantiate(projectilePrefab, transform.position, rotation);
    }
}