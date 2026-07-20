using UnityEngine;

public class CameraSuiveur : MonoBehaviour
{
    public Transform cible;
    public Vector3 decalage = new Vector3(0f, 10f, -7f);

    void LateUpdate()
    {
        if (cible != null)
        {
            transform.position = cible.position + decalage;
        }
    }
}