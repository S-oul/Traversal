using System;
using UnityEngine;

namespace Game.Scripts
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private BoardManager boardManager;
        [SerializeField] private GameParameters parameters;
        
        
        public void StartGame()
        {
            print("Starting game");
            Player blue = boardManager.bluePlayer;
            Player red = boardManager.redPlayer;
            
        }
    }
}