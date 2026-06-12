using System;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Experimental.Rendering.Universal;
using Il2CppInterop.Runtime.Injection;

namespace TheLastGasStation.AspectFix;

[BepInPlugin("black.thelastgasstation.aspectfix", "The Last Gas Station Aspect Fix", "0.1.0")]
public class AspectFixPlugin : BasePlugin
{
    internal static BepInEx.Logging.ManualLogSource LogSource = BepInEx.Logging.Logger.CreateLogSource("AspectFix");

    public override void Load()
    {
        LogSource.LogInfo("Aspect Fix loading...");
        ClassInjector.RegisterTypeInIl2Cpp<AspectFixBehaviour>();
        var host = new GameObject("AspectFixHost");
        UnityEngine.Object.DontDestroyOnLoad(host);
        host.hideFlags = HideFlags.HideAndDontSave;
        host.AddComponent<AspectFixBehaviour>();
        SceneManager.sceneLoaded += (UnityEngine.Events.UnityAction<Scene, LoadSceneMode>)(Action<Scene, LoadSceneMode>)OnSceneLoaded;
        LogSource.LogInfo("Aspect Fix loaded.");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        LogSource.LogInfo($"OnSceneLoaded: {scene.name}, mode: {mode}");
        TryPatchAllCameras();
    }

    internal static void TryPatchAllCameras()
    {
        try
        {
            var cams = UnityEngine.Object.FindObjectsOfType<Camera>();
            foreach (var cam in cams)
            {
                ApplyToCamera(cam);
            }
        }
        catch (Exception ex)
        {
            LogSource.LogError($"Error in TryPatchAllCameras: {ex}");
        }
    }

    internal static void ApplyToCamera(Camera cam)
    {
        if (cam == null) return;
        try
        {
            float targetAspect = (float)Screen.width / Math.Max(1, Screen.height);
            bool changed = false;
            
            var ppc = cam.GetComponent<PixelPerfectCamera>();
            if (ppc != null && ppc.enabled)
            {
                ppc.enabled = false;
                LogSource.LogInfo($"Disabled PixelPerfectCamera component on '{cam.name}'.");
                changed = true;
            }

            // Check if rect or aspect needs patching
            if (Math.Abs(cam.aspect - targetAspect) > 0.001f ||
                cam.rect.x != 0f || cam.rect.y != 0f || cam.rect.width != 1f || cam.rect.height != 1f)
            {
                cam.aspect = targetAspect;
                cam.rect = new Rect(0f, 0f, 1f, 1f);
                cam.ResetAspect();
                cam.aspect = targetAspect;
                changed = true;
            }
            
            if (changed)
            {
                LogSource.LogInfo($"Patched Camera '{cam.name}' - Set Aspect: {cam.aspect}, Rect: {cam.rect}");
            }
        }
        catch (Exception ex)
        {
            LogSource.LogError($"Camera patch failed on {cam.name}: {ex}");
        }
    }
}

public class AspectFixBehaviour : MonoBehaviour
{
    public AspectFixBehaviour(IntPtr ptr) : base(ptr) { }
    public AspectFixBehaviour() : base(ClassInjector.DerivedConstructorPointer<AspectFixBehaviour>())
    {
        ClassInjector.DerivedConstructorBody(this);
    }

    private int _lastWidth = -1;
    private int _lastHeight = -1;

    public void Start()
    {
        AspectFixPlugin.LogSource.LogInfo("AspectFixBehaviour Start called.");
    }

    public void Update()
    {
        if (Screen.width != _lastWidth || Screen.height != _lastHeight)
        {
            AspectFixPlugin.LogSource.LogInfo($"Screen size changed or initialized: {_lastWidth}x{_lastHeight} -> {Screen.width}x{Screen.height}");
            _lastWidth = Screen.width;
            _lastHeight = Screen.height;
            AspectFixPlugin.TryPatchAllCameras();
        }
        else if (Time.frameCount % 120 == 0)
        {
            AspectFixPlugin.TryPatchAllCameras();
        }
    }
}