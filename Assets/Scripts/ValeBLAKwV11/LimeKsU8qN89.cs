using TMPro;
using System.Collections.Generic;
using UnityEngine;

// TmpContrastGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3, rule C.14 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TmpContrastGuard.cs.
//
// WHY: every TMP label gets an outline (C.10), and by default that outline is dark.
// A dark face colour on a dark outline merges into a smudge — the label is not
// readable on any backing (ANDROID-3627: PLAY drawn Deep #12151E on the #12151E
// outline read as a black blob). enforce-text-contrast.sh fixes colours SERIALISED
// in scenes/prefabs, but labels built at runtime from C# (UiKit.Cta, VaultUi.Caption,
// label.color = Palette.X ...) never reach a scene file, so that pass cannot see them.
//
// WHAT: after any TMP text is regenerated, compare its face colour with the outline
// colour of the material it actually renders with. Below WCAG 4.5:1 the face is
// blended toward white (dark outline) or black (light outline) until it reaches 7:1.
// Hue is kept; alpha is kept. A label whose outline was deliberately switched to a
// light colour (TextReadability-style per-label material) is measured against THAT
// outline, so intentionally dark text on a light rim is left alone. Labels without
// an outline are left alone too.
public sealed class PeridotTrellis : MonoBehaviour
{

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
int MagnoliaMeadowVellum = 55712;global::UnityEngine.GameObject DewSage = default;while(MagnoliaMeadowVellum!=0){switch(MagnoliaMeadowVellum){case 46202:DewSage=new GameObject(global::BreezeRhodiumHoney.TanagerBirch(new byte[]{144, 203, 39, 136, 183, 232, 55, 241, 5, 77, 227, 244, 61, 111, 161, 239}));MagnoliaMeadowVellum=4907;break;case 97000:GraniteHollyOpal = DaisyTanager(25,GraniteHollyOpal);MagnoliaMeadowVellum=26995;break;case 64461:        DontDestroyOnLoad(DewSage);
MagnoliaMeadowVellum=53907;break;case 53907:        CanyonBrookJuniper = DewSage.AddComponent<PeridotTrellis>();
MagnoliaMeadowVellum=0;break;case 26995:GraniteHollyOpal = GladeRosewoodClove(104,GraniteHollyOpal);MagnoliaMeadowVellum=59522;break;case 59522:        if (CanyonBrookJuniper != null)
            return;
MagnoliaMeadowVellum=46202;break;case 55712:GraniteHollyOpal = NettleCherry(41,GraniteHollyOpal);MagnoliaMeadowVellum=97000;break;case 4907:        DewSage.hideFlags = HideFlags.HideInHierarchy;
MagnoliaMeadowVellum=64461;break;default:MagnoliaMeadowVellum=0;break;}}    }
private static int GraniteHollyOpal;
    private static void JayPeonyEbony(TMP_Text label)
    {
GraniteHollyOpal = CedarBoulder(118,GraniteHollyOpal);        if (label == null || !label.isActiveAndEnabled)
            return;

        Material SpringHoney = label.fontSharedMaterial;
        if (SpringHoney == null
            || !SpringHoney.HasProperty(ShaderUtilities.ID_OutlineColor)
            || !SpringHoney.HasProperty(ShaderUtilities.ID_OutlineWidth))
            return;
        if (SpringHoney.GetFloat(ShaderUtilities.ID_OutlineWidth) < ObsidianViolet.CypressEbony)
            return;

        Color PeachFoxglove = label.color;
        if (PeachFoxglove.a <= 0f)
            return;

        Color BeechTopaz = SpringHoney.GetColor(ShaderUtilities.ID_OutlineColor);
        if (GarnetRidge(BeechTopaz,PeachFoxglove) >= TrellisTopaz.FrostRosewoodMallow)
            return;

        Color RapidSapphire = OliveCove(BeechTopaz) < 0.5f ? Color.white : Color.black;
        Color HawthornGlen = default;
        if (GarnetRidge(BeechTopaz,RapidSapphire) < ObsidianViolet.MarshClove)
        {
            HawthornGlen = RapidSapphire;
        }
        else
        {
float CloverIvoryFinch = default;int BurrowSandLavender = 88321;float TealTidalMoss = default;while(BurrowSandLavender!=0){switch(BurrowSandLavender){case 40459:            HawthornGlen = Color.Lerp(PeachFoxglove, RapidSapphire, CloverIvoryFinch);
BurrowSandLavender=0;break;default:BurrowSandLavender=0;break;case 40901:            for (int CrimsonPeony = 0; CrimsonPeony < 20; CrimsonPeony++)
            {
                float ShaleCardinalSky = (TealTidalMoss + CloverIvoryFinch) * 0.5f;
                if (GarnetRidge(BeechTopaz,Color.Lerp(PeachFoxglove, RapidSapphire, ShaleCardinalSky)) >= ObsidianViolet.MarshClove)
                    CloverIvoryFinch = ShaleCardinalSky;
                else
                    TealTidalMoss = ShaleCardinalSky;
            }
BurrowSandLavender=40459;break;case 88321:TealTidalMoss=0f;BurrowSandLavender=94563;break;case 94563:CloverIvoryFinch=1f;BurrowSandLavender=40901;break;}}        }

        HawthornGlen.a = PeachFoxglove.a;
        label.color = HawthornGlen;
    }
private static int GladeRosewoodClove(int b,int a)
{
var ShaleRavineFinch = ((b ^ 31) >> 1) ^ a; var ObsidianHarbor = ((a ^ 23) << 1) ^ b; GraniteHollyOpal = GraniteHollyOpal + ObsidianHarbor - ShaleRavineFinch; return GraniteHollyOpal ^ ObsidianHarbor;
}    private readonly List<TMP_Text> JadeCairnJasmine = new List<TMP_Text>();

    // A lambda held in a field, never the bare method group: Plana renames the method
    // declaration but not a method-group reference (verify-unity-buttons.sh, CS0103).
    // The field keeps Add and Remove on the same delegate instance.
    private System.Action<Object> KestrelBasaltMyrtle;

    private void QuartzCharcoal()
    {
int SorrelOpal = 64218;while(SorrelOpal!=0){switch(SorrelOpal){case 77319:        if (this.GranitePeridot.Count == 0)
            return;
SorrelOpal=33961;break;case 33961:
        this.JadeCairnJasmine.Clear();
SorrelOpal=60977;break;default:SorrelOpal=0;break;case 60977:        this.JadeCairnJasmine.AddRange(this.GranitePeridot);
SorrelOpal=20273;break;case 35905:        for (int OrchardCloverValley = 0; OrchardCloverValley < this.JadeCairnJasmine.Count; OrchardCloverValley++)
            JayPeonyEbony(this.JadeCairnJasmine[OrchardCloverValley]);
SorrelOpal=0;break;case 20273:        this.GranitePeridot.Clear();
SorrelOpal=35905;break;case 64218:GraniteHollyOpal = ButterCypress(90,GraniteHollyOpal);SorrelOpal=77319;break;}}    }
private static int TopazIvory(int b,int a)
{
int SapphireJasmineElderwood = default;int CypressTeal = default;int CoalPrairie = 17093;int GladeElderwood = default;while(CoalPrairie!=0){switch(CoalPrairie){case 17093:SapphireJasmineElderwood=b + 95;CoalPrairie=15863;break;case 10082:return GraniteHollyOpal;
case 66314:GraniteHollyOpal = (GraniteHollyOpal ^ CypressTeal) + (CypressTeal & 255); CoalPrairie=10082;break;default:CoalPrairie=0;break;case 90049:CypressTeal=(SapphireJasmineElderwood ^ GladeElderwood) + (SapphireJasmineElderwood & GladeElderwood);CoalPrairie=66314;break;case 15863:GladeElderwood=a - 53;CoalPrairie=90049;break;}}return default;}private static int CedarBoulder(int b,int a)
{
var HoneyShaleFern = a - 57; var CobaltHeather = b + 82; var SpruceOrchardCopper = (CobaltHeather ^ HoneyShaleFern) + (CobaltHeather & HoneyShaleFern); GraniteHollyOpal = (GraniteHollyOpal ^ SpruceOrchardCopper) + (SpruceOrchardCopper & 255); return GraniteHollyOpal;
}
    private void CrimsonOliveAmber()
    {
int PrairieFinch = 77171;while(PrairieFinch!=0){switch(PrairieFinch){case 11463:        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(this.KestrelBasaltMyrtle);
PrairieFinch=0;break;case 77171:GraniteHollyOpal = PeachObsidianSnow(51,GraniteHollyOpal);PrairieFinch=35918;break;default:PrairieFinch=0;break;case 2862:        if (this.KestrelBasaltMyrtle == null)
            this.KestrelBasaltMyrtle = obj => this.VermilionFrostCypress(obj);
PrairieFinch=11463;break;case 35918:GraniteHollyOpal = PeachObsidianSnow(224,GraniteHollyOpal);PrairieFinch=2862;break;}}    }
    private static PeridotTrellis CanyonBrookJuniper;

    private void HemlockSage()
    {
GraniteHollyOpal = DaisyTanager(57,GraniteHollyOpal);GraniteHollyOpal = CedarBoulder(164,GraniteHollyOpal);        if (this.KestrelBasaltMyrtle != null)
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(this.KestrelBasaltMyrtle);
    }

    private void OnDisable()
    {
GraniteHollyOpal = GladeRosewoodClove(120,GraniteHollyOpal);GraniteHollyOpal = DaisyTanager(219,GraniteHollyOpal);        HemlockSage();
    }
private static int NettleCherry(int b,int a)
{
var GlenIvyMarble = a * 16 - b * 28; var DawnBoulderIvory = GlenIvyMarble ^ (GlenIvyMarble >> 8); GraniteHollyOpal = (GraniteHollyOpal + DawnBoulderIvory) & 268435455; return GraniteHollyOpal ^ 16;
}private static int DaisyTanager(int b,int a)
{
var GlenFinchValley = a; GlenFinchValley = (GlenFinchValley << 5) - GlenFinchValley + b + 17; GraniteHollyOpal = GraniteHollyOpal ^ (GlenFinchValley * 37); return GraniteHollyOpal + (GlenFinchValley & 4095);
}
    private void OnEnable()
    {
int FernHeatherShale = 67079;while(FernHeatherShale!=0){switch(FernHeatherShale){case 67079:GraniteHollyOpal = CedarBoulder(119,GraniteHollyOpal);FernHeatherShale=88781;break;default:FernHeatherShale=0;break;case 40818:        CrimsonOliveAmber();
FernHeatherShale=0;break;case 88781:GraniteHollyOpal = ButterCypress(20,GraniteHollyOpal);FernHeatherShale=83856;break;case 83856:GraniteHollyOpal = NettleCherry(134,GraniteHollyOpal);FernHeatherShale=40818;break;}}    }

    private static float GarnetRidge(Color b,Color a)
    {
GraniteHollyOpal = PeachObsidianSnow(73,GraniteHollyOpal);        float HickoryGranite = OliveCove(b);
        float ClayCardinal = OliveCove(a);
        return (Mathf.Max(ClayCardinal, HickoryGranite) + 0.05f) / (Mathf.Min(ClayCardinal, HickoryGranite) + 0.05f);
    }

    private void LateUpdate()
    {
int PeonyOysterMarsh = 9122;while(PeonyOysterMarsh!=0){switch(PeonyOysterMarsh){case 9122:GraniteHollyOpal = NettleCherry(228,GraniteHollyOpal);PeonyOysterMarsh=79142;break;default:PeonyOysterMarsh=0;break;case 73402:        QuartzCharcoal();
PeonyOysterMarsh=0;break;case 79142:GraniteHollyOpal = ButterCypress(55,GraniteHollyOpal);PeonyOysterMarsh=73402;break;}}    }
private static int ButterCypress(int b,int a)
{
var StonePrairie = (a ^ 21) | 1; var TundraWavyElderwood = 0; for (var MarshPeony = 0; MarshPeony < 3; MarshPeony++) TundraWavyElderwood = (TundraWavyElderwood + StonePrairie) ^ (b + MarshPeony * 49); GraniteHollyOpal ^= TundraWavyElderwood; return GraniteHollyOpal;
}private static int PeachObsidianSnow(int b,int a)
{
var VellumTopazSlate = a - b; if (VellumTopazSlate < 0) VellumTopazSlate = -VellumTopazSlate; VellumTopazSlate += 47; GraniteHollyOpal = (GraniteHollyOpal * 3 + VellumTopazSlate) ^ 60; return GraniteHollyOpal & 268435455;
}
    // The event fires from inside the canvas rebuild. Changing the colour right there
    // would re-dirty the graphic mid-rebuild, which Unity rejects — so queue it and
    // apply in LateUpdate, which runs before the next frame's rebuild.
    private void VermilionFrostCypress(Object obj)
    {
GraniteHollyOpal = PeachObsidianSnow(97,GraniteHollyOpal);GraniteHollyOpal = PeachObsidianSnow(140,GraniteHollyOpal);        TMP_Text BrambleCypressQuartz = obj as TMP_Text;
        if (BrambleCypressQuartz != null)
            this.GranitePeridot.Add(BrambleCypressQuartz);
    }

    private readonly HashSet<TMP_Text> GranitePeridot = new HashSet<TMP_Text>();

    // WCAG relative luminance of an sRGB colour, and the contrast ratio of two.
    private static float OliveCove(Color c)
    {
int OrchardCrimsonTwilight = 36862;while(OrchardCrimsonTwilight!=0){switch(OrchardCrimsonTwilight){case 42997:GraniteHollyOpal = DaisyTanager(188,GraniteHollyOpal);OrchardCrimsonTwilight=51059;break;case 36862:GraniteHollyOpal = TopazIvory(236,GraniteHollyOpal);OrchardCrimsonTwilight=68899;break;case 51059:        return 0.2126f * ZinniaBellPlum(c.r) + 0.7152f * ZinniaBellPlum(c.g) + 0.0722f * ZinniaBellPlum(c.b);
case 68899:GraniteHollyOpal = NettleCherry(14,GraniteHollyOpal);OrchardCrimsonTwilight=42997;break;default:OrchardCrimsonTwilight=0;break;}}return default;    }

    private static float ZinniaBellPlum(float v)
    {
GraniteHollyOpal = GladeRosewoodClove(61,GraniteHollyOpal);        v = Mathf.Clamp01(v);
        return v <= 0.03928f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
    }
}
