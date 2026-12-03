using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    public bool IsGamePaused = false;
    public DataObject currentGameData;

    //Class that will be trascripted and saved as a json file
    public class DataObject
    {
        //Basic position data
        public Vector2 playerPosition;
        /*public Scene playerScene;*/
        
        //Upgrades
        public bool hasGrapplingArm;
        public bool hasHydraulicArm;
        public bool hasWreckingBall;
        public bool hasRocketBoots;
        public bool hasRemoteArm;
        public bool hasRocketFist;
        
        //To do, world changes and encounter bools
    }

    public void NewGame()
    {
        currentGameData = new DataObject()
        {
            playerPosition = Vector2.zero,
            /*playerScene = InitialScene; */

            hasGrapplingArm = false,
            hasHydraulicArm = false,
            hasWreckingBall = false,
            hasRocketBoots = false,
            hasRemoteArm = false,
            hasRocketFist = false
        };
    }
    
    public void SaveGame()
    {
        currentGameData.playerPosition = playerController.Instance.transform.position;
        /*currentGameData.playerScene = SceneManager.GetActiveScene();*/
        
        string json = JsonUtility.ToJson(currentGameData);
        File.WriteAllText(Application.persistentDataPath + "/saveFile.txt", json);
        
        if (File.Exists(Application.persistentDataPath + "/saveFile.txt")) {Debug.Log("Saved Game");}
        else { Debug.Log("Game not saved or not found?????? What???");}
    }

    public void LoadGame()
    {
        if (File.Exists(Application.persistentDataPath + "/saveFile.txt"))
        {
            Debug.Log("Loaded");
            string json = File.ReadAllText(Application.persistentDataPath + "/saveFile.txt");
            currentGameData = JsonUtility.FromJson<DataObject>(json);
        }
        else { Debug.Log("Game save doesnt exist");}
    }
}
