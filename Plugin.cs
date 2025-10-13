using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using System;
using System.Reflection;

namespace ShowCoopName;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;

    private static FieldInfo rectField;
    private static FieldInfo canvasField;

    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} loaded!");

        var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);

        // Get HUDCoopPlayer
        var hudType = Type.GetType("HUDCoopPlayer, Assembly-CSharp");
        if (hudType == null)
        {
            Logger.LogWarning("HUDCoopPlayer type not found!");
            return;
        }

        rectField = hudType.GetField("m_RectTransform", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        canvasField = hudType.GetField("m_CanvasGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        // Get UpdateSizeAndOpacity
        var method = hudType.GetMethod("UpdateSizeAndOpacity", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        if (method == null)
        {
            Logger.LogWarning("UpdateSizeAndOpacity method not found!");
            return;
        }

        // Apply postfix
        var postfix = typeof(Plugin).GetMethod(nameof(UpdateSizeAndOpacityPostfix), BindingFlags.Static | BindingFlags.NonPublic);
        harmony.Patch(method, postfix: new HarmonyMethod(postfix));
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
}
