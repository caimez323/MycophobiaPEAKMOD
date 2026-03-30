using HarmonyLib;
using UnityEngine.InputSystem;

namespace Mycophobia.Patches
{

    [HarmonyPatch(typeof(GUIManager))]
    internal class GUIManagerPatch
    {
        [HarmonyPatch(nameof(GUIManager.LateUpdate))]
        [HarmonyPostfix]
        private static void ShowWin(EndgameCounter ___endgame)
        {
            if (Keyboard.current.digit5Key.wasPressedThisFrame || Keyboard.current.kKey.wasPressedThisFrame)
            {
                ___endgame.Win();
            }
            if (Keyboard.current.digit6Key.wasPressedThisFrame || Keyboard.current.oKey.wasPressedThisFrame)
            {
                ___endgame.winGroup.gameObject.SetActive(false);
            }
        }

    }
}
