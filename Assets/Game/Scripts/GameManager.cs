using System;
using UnityEngine;

namespace Game.Scripts
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private BoardManager boardManager;
        [SerializeField] private GameParameters _parameters;

        public GameParameters parameters
        {
            get => _parameters;
            set => _parameters = value;
        }


        public void StartGame()
        {
            print("Starting game");
            Player blue = boardManager.bluePlayer;
            Player red = boardManager.redPlayer;
            
        }
    }
}