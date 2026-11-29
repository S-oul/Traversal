using Game.Scripts;
using TMPro;
using UnityEngine;

namespace Game
{
    public class CountDown : MonoBehaviour
    {
        [SerializeField] float timeLeft;
        [SerializeField] private TMP_Text text;
        [SerializeField] GameManager gameManager;

        void Start()
        {
            timeLeft = gameManager.parameters.BaseTime;
        }
        void Update()
        {
            timeLeft -= Time.deltaTime;
            text.text = "Time Left:" + Mathf.Round(timeLeft);
            if(timeLeft <= 0) text.text = "t'es à chier";
        }
    }
}