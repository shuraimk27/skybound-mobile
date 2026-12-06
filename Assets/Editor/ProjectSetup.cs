using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Skybound.EditorTools
{
    /// <summary>
    /// Creates the one scene the project needs the first time it is opened, and keeps
    /// the build settings pointed at it. The scene contains only the bootstrap and a
    /// camera — everything else is built at runtime, which is why the repository has
    /// no binary scene blobs to go stale.
    /// </summary>
    public static class ProjectSetup
    {
        public const string ScenePath = "Assets/Scenes/Game.unity";
        const string ScenesFolder = "Assets/Scenes";

        [InitializeOnLoadMethod]
        static void OnLoad()
        {
            EditorApplication.delayCall += EnsureScene;
        }

        [MenuItem("Skybound/Rebuild Game Scene")]
        public static void RebuildScene()
        {
            if (File.Exists(ScenePath)) AssetDatabase.DeleteAsset(ScenePath);
            CreateScene();
        }

        [MenuItem("Skybound/Open Game Scene")]
        public static void OpenScene()
        {
            EnsureScene();
            if (!File.Exists(ScenePath)) return;
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }

        static void EnsureScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            if (!File.Exists(ScenePath)) CreateScene();
            EnsureBuildSettings();
        }

        static void CreateScene()
        {
            if (!AssetDatabase.IsValidFolder(ScenesFolder))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);

            GameObject game = new GameObject("Game");
            game.AddComponent<GameBootstrap>();
            SceneManager.MoveGameObjectToScene(game, scene);

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = Tuning.CameraSize;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Palette.Background;
            cameraObject.AddComponent<AudioListener>();
            SceneManager.MoveGameObjectToScene(cameraObject, scene);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorSceneManager.CloseScene(scene, true);
            AssetDatabase.Refresh();

            EnsureBuildSettings();

            if (string.IsNullOrEmpty(EditorSceneManager.GetActiveScene().path))
                EditorSceneManager.OpenScene(ScenePath);

            Debug.Log("[Skybound] Game scene created at " + ScenePath);
        }

        static void EnsureBuildSettings()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            for (int i = 0; i < scenes.Length; i++)
            {
                if (scenes[i].path == ScenePath)
                {
                    if (!scenes[i].enabled) scenes[i].enabled = true;
                    return;
                }
            }

            List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>(scenes);
            list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
