using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public float score = 0f;
    public float pointsBase = 10f;
    public float pointsParSeconde = 10f;
    public float monteeParSeconde = 2f;
    public float pointsMax = 50f;
    public TextMeshProUGUI texteScore;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        pointsParSeconde += monteeParSeconde * Time.deltaTime;

        if (pointsParSeconde > pointsMax)
        {
            pointsParSeconde = pointsMax;
        }

        score += pointsParSeconde * Time.deltaTime;

        if (texteScore != null)
        {
            texteScore.text = "Score : " + Mathf.Floor(score).ToString()
                + "\nMultiplicateur : x" + (pointsParSeconde / pointsBase).ToString("F1");
        }
    }


    public void AjouterScore(float points)
    {
        score += points;
    }

    public void SubirCoup()
    {
        pointsParSeconde = pointsBase;
        Debug.Log("Coup reçu, multiplicateur réinitialisé.");
    }
}