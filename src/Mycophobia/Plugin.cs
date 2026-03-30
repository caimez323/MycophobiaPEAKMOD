using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Mycophobia;

[BepInAutoPlugin]
public partial class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log { get; private set; } = null!;
    internal static string ModFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;

    private readonly Harmony _harmony = new(Id);

    private void Awake()
    {
        Log = Logger;
        _harmony.PatchAll(Assembly.GetExecutingAssembly());
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Log.LogInfo($"Plugin {Name} is loaded!");
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Log.LogInfo($"Scène chargée : {scene.name}");

        foreach (var tracker in GameObject.FindObjectsOfType<MushroomBounceBadgeTracker>())
        {
            if (!tracker.gameObject.name.Contains("Flat Top")) continue;

            foreach (var rend in tracker.GetComponentsInChildren<MeshRenderer>(true))
            {
                Log.LogInfo($"  → {rend.gameObject.name} : {rend.materials.Length} material(s)");

                Material[] newMats = new Material[rend.materials.Length];

                for (int i = 0; i < rend.materials.Length; i++)
                {
                    Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));

                    switch (i)
                    {
                        case 0:
                            // Corps principal — couleur unie ou texture
                            mat.SetColor("_BaseColor", Color.red);
                            // Décommente pour utiliser une texture PNG :
                            // mat.SetTexture("_BaseMap", ChargerTexture("corps.png"));
                            break;

                        case 1:
                            // Points/taches
                            mat.SetColor("_BaseColor", Color.white);
                            // Décommente pour utiliser une texture PNG :
                            // mat.SetTexture("_BaseMap", ChargerTexture("texture.png"));
                            break;

                        default:
                            // Slots supplémentaires inattendus
                            mat.SetColor("_BaseColor", Color.grey);
                            Log.LogWarning($"    Slot inattendu [{i}] sur {rend.gameObject.name}");
                            break;
                    }

                    newMats[i] = mat;
                }

                rend.materials = newMats;
            }

            Log.LogInfo($"Patché : {tracker.gameObject.name}");
        }
    }

    private static Texture2D ChargerTexture(string nomFichier)
    {
        string path = Path.Combine(ModFolder, nomFichier);

        if (!File.Exists(path))
        {
            Log.LogWarning($"Texture introuvable : {path}");
            return null!;
        }

        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(path));
        Log.LogInfo($"Texture chargée : {nomFichier}");
        return tex;
    }
}
