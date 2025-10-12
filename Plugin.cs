using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using System;

namespace ShowCoopName;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;

    private void Awake()
    {
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

        var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);

        // Recupera o tipo e método
        var hudType = Type.GetType("HUDCoopPlayer, Assembly-CSharp");
        if (hudType != null)
        {
            var method = hudType.GetMethod("UpdateSizeAndOpacity",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);

            var prefix = typeof(Plugin).GetMethod(nameof(UpdateSizeAndOpacityPrefix),
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);

            harmony.Patch(method, new HarmonyMethod(prefix));
        }
    }

    private static bool UpdateSizeAndOpacityPrefix(object __instance)
    {
        var type = __instance.GetType();
        var rectField = type.GetField("m_RectTransform", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        var canvasField = type.GetField("m_CanvasGroup", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);

        var rect = rectField?.GetValue(__instance) as RectTransform;
        var canvas = canvasField?.GetValue(__instance) as CanvasGroup;

        if (rect != null) rect.localScale = Vector3.one;
        if (canvas != null) canvas.alpha = 1f;

        return false; // ignora método original
    }
}
