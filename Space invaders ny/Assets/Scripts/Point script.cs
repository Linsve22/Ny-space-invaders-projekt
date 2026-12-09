using TMPro;
using UnityEngine;

public class Pointscript : MonoBehaviour
{
    [SerializeField] int pointAmount;
    
        
    [SerializeField] TextMeshProUGUI ScoreText;

    private void Update()
    {

        ScoreText.text = "Points" + pointAmount.ToString();

    }
    public void AddScore(int addedscore)
    {

        pointAmount += addedscore;

    }


}






