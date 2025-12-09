using UnityEngine;
using TMPro;

public class GamemasterController : MonoBehaviour
{
    public GameObject canvas;
    public TMP_Text message;
    public GameObject readyButton;
    public GameObject[] stars;

    public bool gameStarted = false;
    public float startTime = 0f;

    void Start()
    {
        // No mostrar nada al inicio
        canvas.SetActive(false);
        readyButton.SetActive(false);

        stars = GameObject.FindGameObjectsWithTag("Star");
        foreach (var star in stars)
            star.SetActive(false);
    }

    public void PlayerReady()
    {
        gameStarted = true;
        startTime = Time.time;
        canvas.SetActive(false);
        readyButton.SetActive(false);

        foreach (var star in stars)
            star.SetActive(true);
            
    }

    public bool AllStarsCollected()
    {
        foreach (var star in stars)
        {
            if (star.activeSelf) return false;
        }
        return true;
    }

    

}
