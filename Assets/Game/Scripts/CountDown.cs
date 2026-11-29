using TMPro;
using UnityEngine;

namespace Game
{
    public class CountDown : MonoBehaviour
    {
        [SerializeField] float timeLeft = 15.0f;
	
        [SerializeField] private TMP_Text text;
        
        void Update()
        {
            timeLeft -= Time.deltaTime;
            text.text = "Time Left:" + Mathf.Round(timeLeft);
            if(timeLeft <= 0) text.text = "t'es à chier";
        }
    }
}