using HarmonyLib;

namespace Friends4Ever.patches;

[HarmonyPatch(typeof(CuteFishHandTarget))]
public class CuteFishHandTargetPatches
{

    [HarmonyPatch(nameof(CuteFishHandTarget.OnHandHover))]
    [HarmonyPostfix]
    public static void OnHandHover_PostFix(CuteFishHandTarget __instance)
    {

        if (true)//(!Rocket.IsAnyRocketReady && !__instance.AllowedToInteract())
        {
            if (!GameInput.GetButtonDown(GameInput.Button.RightHand) || __instance.state != CuteFishHandTarget.State.None)
            {
                string text = string.Empty;
                text = (__instance.cuteFish.followingPlayer ? "FishStopFollow" : "FishStartFollow");
                text = LanguageCache.GetButtonFormat(text, GameInput.Button.RightHand);
                HandReticle.main.SetText(HandReticle.TextType.HandSubscript, text, false, GameInput.Button.None);
                return;
            }

            __instance.state = CuteFishHandTarget.State.Command;
            __instance.commandAnimationStared = false;
        }
    }
    
}
    