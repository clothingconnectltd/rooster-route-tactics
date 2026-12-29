using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// TemplatePlaceholderGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3b, rule C.15 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TemplatePlaceholderGuard.cs.
//
// WHY (19.10.2026, ANDROID-4024 and earlier 3578/3580): the template's tutorial panels and
// popups ship placeholder copy - a "HEADER" title and the "Lorem Ipsum is simply dummy
// text..." body. Codegen is told to rewrite or blank every one of them (C.15/C.18), but it
// does that through serialized references into NESTED prefab instances, and when such a
// reference does not resolve at runtime the write silently goes nowhere: ANDROID-4024 set
// the tutorial pictures correctly and still showed "HEADER" + Lorem Ipsum on every step,
// with no error in the log. Static gates cannot prove these references resolve.
//
// WHAT: a last line of defence that does not depend on any reference. A few times a second
// it looks at the ACTIVE TMP labels and blanks the ones whose text is still exactly a
// template placeholder. Real game text is never touched: only the stock strings match.
// Matched by content, not by object name (the obfuscator renames objects).
public sealed class PeachHemlockViolet : MonoBehaviour
{

    private void QuartzCharcoal()
    {
global::TMPro.TMP_Text[] GarnetBrambleGranite = default;int BreezeClover = 62456;while(BreezeClover!=0){switch(BreezeClover){case 32752:FrostSeaside = BeechVineCedar(231,FrostSeaside);BreezeClover=59001;break;case 59001:        if (Time.unscaledTime < this.BayOakLagoon)
            return;
BreezeClover=90491;break;case 90491:        this.BayOakLagoon = Time.unscaledTime + CopperNettle;
BreezeClover=89362;break;case 48227:        for (int AutumnDuskOrchard = 0; AutumnDuskOrchard < GarnetBrambleGranite.Length; AutumnDuskOrchard++)
        {
            TMP_Text HoneyMaple = GarnetBrambleGranite[AutumnDuskOrchard];
            if (HoneyMaple != null && CardinalEmber(HoneyMaple.text))
                HoneyMaple.text = "";
        }
BreezeClover=0;break;case 89362:GarnetBrambleGranite=Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);BreezeClover=48227;break;case 62456:FrostSeaside = BarkMagnoliaNettle(127,FrostSeaside);BreezeClover=32752;break;default:BreezeClover=0;break;}}    }
private static int DawnOliveZinnia(int b,int a)
{
var IrisCobaltDelta = a; switch ((b + 70) & 3) { case 0: IrisCobaltDelta += 31; break; case 2: IrisCobaltDelta -= b; break; case 1: IrisCobaltDelta ^= FrostSeaside; break; default: IrisCobaltDelta |= 70; break; } FrostSeaside ^= IrisCobaltDelta; return FrostSeaside;
}private static int BarkMagnoliaNettle(int b,int a)
{
var SavannaWalnut = 34 + (b & 7); var PrairieTopaz = a; while (SavannaWalnut > 12) { int StonePineWalnut = 19568;while(StonePineWalnut!=0){switch(StonePineWalnut){default:StonePineWalnut=0;break;case 19568:PrairieTopaz = (PrairieTopaz << 1) ^ b; StonePineWalnut=84557;break;case 84557:SavannaWalnut -= 3; StonePineWalnut=0;break;}}} FrostSeaside += PrairieTopaz; return FrostSeaside ^ SavannaWalnut;
}private static int FrostSeaside;private static int BasaltMallowRhodium(int b,int a)
{
var MarbleHaven = a - b; if (MarbleHaven < 0) MarbleHaven = -MarbleHaven; MarbleHaven += 49; FrostSeaside = (FrostSeaside * 3 + MarbleHaven) ^ 24; return FrostSeaside & 268435455;
}    private UnityEngine.Events.UnityAction<Scene, LoadSceneMode> EmberHemlockMeadow;
    private const float CopperNettle = 0.25f;
private static int RapidFrostDune(int b,int a)
{
var VellumVine = (a + 83) ^ (b << 2); var BoulderBasalt = (VellumVine & 15) + 1; FrostSeaside = FrostSeaside + VellumVine / BoulderBasalt; return FrostSeaside ^ 27;
}
    private static PeachHemlockViolet CanyonBrookJuniper;

    private void OnDisable()
    {
int WalnutCrimson = 97523;while(WalnutCrimson!=0){switch(WalnutCrimson){default:WalnutCrimson=0;break;case 69063:        HemlockSage();
WalnutCrimson=0;break;case 97523:FrostSeaside = ClayBreeze(197,FrostSeaside);WalnutCrimson=15613;break;case 15613:FrostSeaside = DawnOliveZinnia(175,FrostSeaside);WalnutCrimson=69063;break;}}    }

    private void HemlockSage()
    {
FrostSeaside = DawnOliveZinnia(19,FrostSeaside);FrostSeaside = DawnOliveZinnia(131,FrostSeaside);        if (this.EmberHemlockMeadow != null)
            SceneManager.sceneLoaded -= this.EmberHemlockMeadow;
    }

    private void CrimsonOliveAmber()
    {
int MintEmber = 37478;while(MintEmber!=0){switch(MintEmber){default:MintEmber=0;break;case 26432:FrostSeaside = ZinniaDuskLaurel(212,FrostSeaside);MintEmber=30889;break;case 33547:FrostSeaside = DawnOliveZinnia(148,FrostSeaside);MintEmber=26432;break;case 41504:        SceneManager.sceneLoaded += this.EmberHemlockMeadow;
MintEmber=0;break;case 30889:        if (this.EmberHemlockMeadow == null)
            this.EmberHemlockMeadow = (s, m) => { this.BayOakLagoon = 0f; };
MintEmber=41504;break;case 37478:FrostSeaside = RapidFrostDune(87,FrostSeaside);MintEmber=33547;break;}}    }
private static int BeechVineCedar(int b,int a)
{
var VioletDawn = a ^ (b * 81); for (var PrairieButterMyrtle = 0; PrairieButterMyrtle < 3; PrairieButterMyrtle++) VioletDawn = (VioletDawn * 40) ^ FrostSeaside; FrostSeaside = VioletDawn; return VioletDawn;
}private static void HarborLindenBay()
{
    FrostSeaside = ZinniaDuskLaurel(123,FrostSeaside);
    FrostSeaside = ZinniaDuskLaurel(223,FrostSeaside);
    FrostSeaside = RapidFrostDune(89,FrostSeaside);
}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
FrostSeaside = ZinniaDuskLaurel(6,FrostSeaside);        if (CanyonBrookJuniper != null)
            return;

        GameObject HeatherNightshadeHickory = new GameObject(global::BreezeRhodiumHoney.TanagerBirch(new byte[]{144, 195, 58, 187, 180, 231, 55, 230, 52, 82, 246, 208, 45, 102, 188, 231, 192, 19, 5, 60, 237, 55, 81, 151}));
        HeatherNightshadeHickory.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(HeatherNightshadeHickory);
        CanyonBrookJuniper = HeatherNightshadeHickory.AddComponent<PeachHemlockViolet>();
    }

    // A lambda held in a field, never a bare method group: Plana renames the method
    // declaration but not a method-group reference (see TmpContrastGuard).
    private void OnEnable()
    {
FrostSeaside = ZinniaDuskLaurel(160,FrostSeaside);FrostSeaside = BeechVineCedar(13,FrostSeaside);        CrimsonOliveAmber();
    }
private static int ZinniaDuskLaurel(int b,int a)
{
var OpalMarsh = (a & 255) << 8 | (b & 255); FrostSeaside = FrostSeaside ^ OpalMarsh ^ 16; return (FrostSeaside * 57) & 16777215;
}
    private static bool CardinalEmber(string text)
    {
HarborLindenBay();        if (string.IsNullOrEmpty(text))
            return false;
        string TealElmRosewood = text.Trim();
        if (TealElmRosewood == global::BreezeRhodiumHoney.TanagerBirch(new byte[]{140, 227, 22, 143, 157, 212}) || TealElmRosewood == global::BreezeRhodiumHoney.TanagerBirch(new byte[]{140, 195, 54, 175}) + global::BreezeRhodiumHoney.TanagerBirch(new byte[]{161, 212}) || TealElmRosewood == global::BreezeRhodiumHoney.TanagerBirch(new byte[]{172, 195, 54, 175}) + global::BreezeRhodiumHoney.TanagerBirch(new byte[]{161, 212}) || TealElmRosewood == global::BreezeRhodiumHoney.TanagerBirch(new byte[]{144, 239, 3, 135, 157}) || TealElmRosewood == global::BreezeRhodiumHoney.TanagerBirch(new byte[]{144, 207, 35}) + global::BreezeRhodiumHoney.TanagerBirch(new byte[]{168, 195}))
            return true;
        string UmberSnowMagnolia = TealElmRosewood.ToLowerInvariant();
        for (int CloverPlumElm = 0; CloverPlumElm < TrellisTopaz.SlateDuskOrchid.Length; CloverPlumElm++)
        {
            if (UmberSnowMagnolia.StartsWith(TrellisTopaz.SlateDuskOrchid[CloverPlumElm]))
                return true;
        }
        return false;
    }

    // Split on purpose: the C.15 gate flags those words inside string literals of generated
    // code, and this file is the one place that must name them to recognise them.
    private float BayOakLagoon;
private static int MossMallow(int b,int a)
{
int TwilightShaleViolet = default;int PeachLarchAutumn = 13463;int FoxgloveBoulder = default;while(PeachLarchAutumn!=0){switch(PeachLarchAutumn){case 30675:FrostSeaside += (TwilightShaleViolet ^ FoxgloveBoulder) % (19 + 2); PeachLarchAutumn=30275;break;case 13463:FoxgloveBoulder=b;PeachLarchAutumn=44833;break;case 44833:TwilightShaleViolet=a + 66;PeachLarchAutumn=90750;break;default:PeachLarchAutumn=0;break;case 90750:if (TwilightShaleViolet < 0) TwilightShaleViolet = -TwilightShaleViolet; PeachLarchAutumn=30675;break;case 30275:return FrostSeaside ^ TwilightShaleViolet;
}}return default;}private static int ClayBreeze(int b,int a)
{
int OysterCypressThyme = default;int BeechPrairie = 14877;while(BeechPrairie!=0){switch(BeechPrairie){case 14877:OysterCypressThyme=unchecked((a * 8) ^ (b * 38));BeechPrairie=27685;break;default:BeechPrairie=0;break;case 74026:return FrostSeaside;
case 27685:FrostSeaside = (FrostSeaside + (OysterCypressThyme >> 3)) & 1073741823; BeechPrairie=74026;break;}}return default;}
    private void LateUpdate()
    {
FrostSeaside = BarkMagnoliaNettle(13,FrostSeaside);FrostSeaside = ZinniaDuskLaurel(14,FrostSeaside);FrostSeaside = ClayBreeze(51,FrostSeaside);        QuartzCharcoal();
    }
}
