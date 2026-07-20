using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float vitesse = 5f;

    [Header("Dash")]
    public float vitesseDash = 20f;
    public float dureeDash = 0.15f;
    public float rechargeDash = 1f;

    private Vector3 derniereDirection = Vector3.forward;
    private bool enDash = false;
    private float timerDash = 0f;
    private float timerRecharge = 0f;

    void Update()
    {
        if (timerRecharge > 0f)
        {
            timerRecharge -= Time.deltaTime;
        }

        if (enDash)
        {
            timerDash -= Time.deltaTime;
            transform.Translate(derniereDirection * vitesseDash * Time.deltaTime, Space.World);

            if (timerDash <= 0f)
            {
                enDash = false;
            }
            return;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 mouvement = new Vector3(horizontal, 0f, vertical);

        if (mouvement != Vector3.zero)
        {
            derniereDirection = mouvement.normalized;
        }

        transform.Translate(mouvement * vitesse * Time.deltaTime, Space.World);

        if (Input.GetKeyDown(KeyCode.Space) && timerRecharge <= 0f)
        {
            enDash = true;
            timerDash = dureeDash;
            timerRecharge = rechargeDash;
        }
    }
}