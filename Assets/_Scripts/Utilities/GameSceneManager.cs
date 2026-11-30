using Eflatun.SceneReference;
using UnityEngine;
/// <summary>
/// Author: https://github.com/iHateThisName
/// </summary>
public class GameSceneManager : PersistentSingleton<GameSceneManager> {
    [field:SerializeField] public SceneReference mainMenuScene { get; private set; }

    [Header("Level/Day Scenes")]
    [field: SerializeField] public SceneReference levelOneScene { get; private set; }
    [field:SerializeField] public SceneReference levelTwoScene { get; private set; }
    [field:SerializeField] public SceneReference levelThreeScene { get; private set; }

    public SceneReference CurrentScene { get; private set; }

    public void LoadScene(SceneReference newScene) {
        this.CurrentScene = newScene;
        UnityEngine.SceneManagement.SceneManager.LoadScene(newScene.Path);
    }
}
