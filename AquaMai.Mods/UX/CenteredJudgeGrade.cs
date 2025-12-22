using AquaMai.Config.Attributes;
using AquaMai.Core.Attributes;
using HarmonyLib;
using Monitor;

namespace AquaMai.Mods.UX;

[ConfigSection(
    name: "Judge Grade Center",
    zh: "",
    en: "Move judge grades (Perfect/Great/etc.) even closer to the center (only works for the innermost grade position!).")]
[EnableGameVersion(23000)]
public class CenteredJudgeGrade
{
    protected const float DefaultDistance = -210.0f;
    
    [ConfigEntry(
        name: "Distance from edge",
        zh: "",
        en: "Distance of the judge grade from the outer edge (the center is around -450)")]
    public static readonly float Distance = DefaultDistance;
    
    [ConfigEntry(
        name: "Only move grades affecting score",
        zh: "",
        en: "Only move grades affecting score, i.e. less than Perfect for normal notes and less than Critical Perfect for Break notes")]
    public static readonly bool OnlyScore = true;
    
    [HarmonyPrefix]
    [HarmonyPatch(typeof(JudgeGrade), "Initialize")]
    private static void PreInitialize(
        JudgeGrade __instance, NoteJudge.ETiming judge, float msec, NoteJudge.EJudgeType type
    )
    {
        // Don't apply the transformation to touch notes
        if (__instance.GetType().IsSubclassOf(typeof (JudgeGrade)))
        {
            return;
        }

        switch (judge)
        {
            case NoteJudge.ETiming.Critical:
                break;
            case NoteJudge.ETiming.FastPerfect:
            case NoteJudge.ETiming.FastPerfect2nd:
            case NoteJudge.ETiming.LatePerfect:
            case NoteJudge.ETiming.LatePerfect2nd:
                if (type != NoteJudge.EJudgeType.Break)
                {
                    break;
                }
                goto default;
            default:
                float[] distPos = Traverse.Create(__instance).Field("_dispPosition").GetValue<float[]>();
                distPos[1] = Distance;
                break;
        }
    }
}
