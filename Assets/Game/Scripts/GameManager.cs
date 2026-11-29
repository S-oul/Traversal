using UnityEngine;

namespace Game.Scripts
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private BoardManager boardManager;
        
        [SerializeField] private Player p1;
        [SerializeField] private Player p2;
        private void Start()
        {
        }
        public void StartGame()
        {
            print("Starting game");
            
        }
    }
}