using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneMerger : MonoBehaviour
{

    public string serverScene;
    public string loggerSceneName;
    
    public TMP_InputField inputUsername;
    public TMP_Text hostButton;
    
    public TMP_Dropdown timePaceChoice;
    public TMP_Dropdown terrainTypesChoice;
    public TMP_Dropdown sideStartChoice;
    
    public string timePace;
    public string terrainType;

    public List<GameObject> toDeactivate = new();
    public List<GameObject> toActivate = new();
    
    private Client _client;
    private bool _isHost;

    public void HostOrNot()
    {
        string username = inputUsername.text;
        
        _client ??= FindAnyObjectByType<Client>();
        
        Debug.Log("[USERNAME] :" + username);

        if (username != null)
        {
            _isHost = !_isHost;

            inputUsername.interactable = !_isHost;
            
            toDeactivate.ForEach(x => x.SetActive(!x.activeSelf));
            toActivate.ForEach(x => x.SetActive(_isHost));
            
            if(_isHost) 
            {
                hostButton.text = "Stop Host";
                SceneManager.LoadScene(serverScene, LoadSceneMode.Additive);
                _client.ConnectToLocal();
            }
            else
            {
                hostButton.text = "Host";
                _client.Disconnect();
                SceneManager.UnloadSceneAsync(serverScene);
            } 
        }
        else
        {
            Debug.Log("Username is empty");
        }
    }

    public void OnStartButtonClick()
    {
        timePace = timePaceChoice.itemText.ToString();
        terrainType = terrainTypesChoice.itemText.ToString();
        Debug.Log("parameters = " + timePace + ", " + terrainType);
    }

    public void Start()
    {
        Scene loggerScene = SceneManager.GetSceneByName(loggerSceneName);
        if (!loggerScene.isLoaded)
        {
            SceneManager.LoadScene(loggerSceneName, LoadSceneMode.Additive);
        }
    }
}
