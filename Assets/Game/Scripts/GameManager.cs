using UnityEngine;

namespace Game.Scripts
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private BoardManager boardManager;
        
        [SerializeField] private Player bluePlayer;
        [SerializeField] private Player redPlayer;
        private void Start()
        {
        }
        public void StartGame()
        {
            print("Starting game");
        }
    }
}