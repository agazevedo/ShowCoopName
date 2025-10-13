using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using System;
using System.Reflection;
using BepInEx.Configuration;

namespace ShowCoopName;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;

    private ConfigEntry<bool> configDebugMode;
    private ConfigEntry<bool> configToggleMod;

    private static FieldInfo rectField;
    private static FieldInfo canvasField;

    private void Awake()
    {
        Logger = base.Logger;
        SetupSettings();
        DebugLog($"Plugin {MyPluginInfo.PLUGIN_GUID} loaded!");

        if (!configToggleMod.Value)
            return;

        var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);

        // Get HUDCoopPlayer
        var hudType = Type.GetType("HUDCoopPlayer, Assembly-CSharp");
        if (hudType == null)
        {
            DebugLogWarning("HUDCoopPlayer type not found!");
            return;
        }

        rectField = hudType.GetField("m_RectTransform", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        canvasField = hudType.GetField("m_CanvasGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        // Get UpdateSizeAndOpacity
        var method = hudType.GetMethod("UpdateSizeAndOpacity", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        if (method == null)
        {
            DebugLogWarning("UpdateSizeAndOpacity method not found!");
            return;
        }

        // Apply postfix
        var postfix = typeof(Plugin).GetMethod(nameof(UpdateSizeAndOpacityPostfix), BindingFlags.Static | BindingFlags.NonPublic);
        harmony.Patch(method, postfix: new HarmonyMethod(postfix));
        DebugLog("HUD patch applied");
    }

    /// <summary>
    /// Harmony Postfix force HUD scale and alpha
    /// </summary>
    private static void UpdateSizeAndOpacityPostfix(object __instance)
    {
        if (__instance == null) return;

        var rect = rectField?.GetValue(__instance) as RectTransform;
        var canvas = canvasField?.GetValue(__instance) as CanvasGroup;

        if (rect != null) rect.localScale = Vector3.one;
        if (canvas != null) canvas.alpha = 1f;
    }

    private void SetupSettings()
    {
        configDebugMode = Config.Bind(
            "Settings",
            "EnableDebugLogs",
            false,
            "Enable debug logging"
        );

        configToggleMod = Config.Bind(
            "Settings",
            "ToggleMod",
            true,
            "Force coop HUD to show player names"
        );
    }

    #region Logging Helpers
    private void DebugLog(string message)
    {
        if (configDebugMode.Value)
            Logger.LogInfo(message);
    }

    private void DebugLogWarning(string message)
    {
        if (configDebugMode.Value)
            Logger.LogWarning(message);
    }
    #endregion
}
