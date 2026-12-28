using BepInEx;
using BepInEx.Logging;
using UnityEngine;

namespace SpectrumRepoStandalone;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string PluginGuid = "com.spectrum.repomod.standalone";
    public const string PluginName = "Spectrum R.E.P.O. Mod (Standalone)";
    public const string PluginVersion = "0.1.0";

    internal static ManualLogSource Log { get; private set; } = null!;

    private bool _showPanel = true;

    private void Awake()
    {
        Log = Logger;
        Logger.LogInfo($"{PluginName} {PluginVersion} loaded. Standalone foundation only; Twitch is not connected yet.");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F8))
            _showPanel = !_showPanel;
    }

    private void OnGUI()
    {
        if (!_showPanel)
            return;

        GUILayout.BeginArea(new Rect(24f, 24f, 360f, 150f), GUI.skin.window);
        GUILayout.Label(PluginName);
        GUILayout.Label("Version " + PluginVersion);
        GUILayout.Space(6f);
        GUILayout.Label("Standalone foundation loaded.");
        GUILayout.Label("Twitch connection: not implemented");
        GUILayout.Label("Game features: migration in progress");
        if (GUILayout.Button("Close panel (F8 to reopen)"))
            _showPanel = false;
        GUILayout.EndArea();
    }
}
