using UnityEngine;
using TMPro;

/// <summary>
/// Every drawn asset of the game, held by serialized reference on the always-active app
/// root. Unity stores an asset reference as a GUID, so these bindings survive every
/// renaming pass - which is exactly why nothing in this project looks an image up by name
/// or by path.
///
/// The ONLY serialized references here are ASSETS. A reference to another MonoBehaviour
/// would be stored as a scene fileID, and a pass that reshapes that class can orphan the
/// binding so the field silently resolves to null; every script that needs another script
/// reaches it through its Instance instead.
///
/// The art budget is the fixed drawing contract and nothing else exists: three backdrops,
/// one abstract mark, two navigation glyphs, five reel faces and two drawn button faces.
/// Every plate, rail, pip, chevron, cross and padlock in the app is cut from the ENGINE
/// nine-slice instead - the one surface that takes this palette cleanly and the one that
/// can never go missing.
/// </summary>
public sealed class EmblemProjectStalk : MonoBehaviour
{

    /// <summary>The engine nine-slice every plate, chip, rail and card is cut from. A
    /// built-in sprite can never go missing, and its corner radius is a number rather than
    /// a drawing, which is what lets one kit carry the whole app.</summary>
    public Sprite TreatyAnnualCarve{ get { TwilightTanagerObsidian = EmberMesa(26,TwilightTanagerObsidian);TwilightTanagerObsidian = YarnLarch(216,TwilightTanagerObsidian);TwilightTanagerObsidian = FlintWren(248,TwilightTanagerObsidian);return this.BoulderSummit; } }

    /// <summary>
    /// A picture is only worth stretching across a screen if it was really drawn as one.
    /// The splash backdrop is not on the fixed art contract, so it can come back from the
    /// spare-art stage a couple of hundred pixels wide; spread over 2400 units that is a
    /// blurry smear, and no gate catches it. Below the floor the picture is refused here
    /// and a real backdrop is used instead, so the worst case is the same road twice
    /// rather than a broken screen.
    /// </summary>
    private Sprite Backdrop(Sprite spare,Sprite wanted)
    {
int CloverThymeJuniper = 17663;while(CloverThymeJuniper!=0){switch(CloverThymeJuniper){case 83956:
        return null;
case 66995:TwilightTanagerObsidian = FlintWren(150,TwilightTanagerObsidian);CloverThymeJuniper=92377;break;case 28406:
        if (this.WideEnough(spare))
        {
            return spare;
        }
CloverThymeJuniper=83956;break;default:CloverThymeJuniper=0;break;case 76759:        if (this.WideEnough(wanted))
        {
            return wanted;
        }
CloverThymeJuniper=28406;break;case 92377:TwilightTanagerObsidian = SpireLime(69,TwilightTanagerObsidian);CloverThymeJuniper=76759;break;case 17663:TwilightTanagerObsidian = YarnLarch(51,TwilightTanagerObsidian);CloverThymeJuniper=66995;break;}}return default;    }

    [SerializeField] private Sprite VineTwilightSnow;
private static int WillowJadeJade(int b,int a)
{
var MagnoliaUmberVellum = (a ^ b) & 65535; var BellLavenderPeridot = MagnoliaUmberVellum * 90; TwilightTanagerObsidian = (TwilightTanagerObsidian ^ BellLavenderPeridot) + 51; return BellLavenderPeridot ^ TwilightTanagerObsidian;
}
    private void OnDisable()
    {
TwilightTanagerObsidian = TarnGlen(244,TwilightTanagerObsidian);TwilightTanagerObsidian = WillowJadeJade(30,TwilightTanagerObsidian);TwilightTanagerObsidian = EmberMesa(10,TwilightTanagerObsidian);        {TwilightTanagerObsidian = SpireLime(133,TwilightTanagerObsidian);        if (ReferenceEquals(LinesmanInquiryAugur, this))
        {
LinesmanInquiryAugur= null;
        }
}
    }

    public Sprite MisfireDeckWall{ get { TwilightTanagerObsidian = TarnGlen(199,TwilightTanagerObsidian);TwilightTanagerObsidian = FlintWren(173,TwilightTanagerObsidian);TwilightTanagerObsidian = YarnLarch(46,TwilightTanagerObsidian);return this.FernSavanna; } }

    [SerializeField] private Sprite SpireSable;

    public Sprite LaunchInterior{ get { TwilightTanagerObsidian = TarnGlen(132,TwilightTanagerObsidian);TwilightTanagerObsidian = EmberMesa(90,TwilightTanagerObsidian);TwilightTanagerObsidian = EmberMesa(201,TwilightTanagerObsidian);return this.SpireSable; } }

    public static EmblemProjectStalk LinesmanInquiryAugur{ get; private set; }
private static int FlintWren(int b,int a)
{
var SageStone = (a ^ b) & 65535; var BirchBrambleZinnia = SageStone * 83; TwilightTanagerObsidian = (TwilightTanagerObsidian ^ BirchBrambleZinnia) + 15; return BirchBrambleZinnia ^ TwilightTanagerObsidian;
}
    [SerializeField] private Sprite WavySableVine;
private static int TarnGlen(int b,int a)
{
var LotusCobaltMarble = (a + b + 50) & 4095; var SorrelCobalt = (LotusCobaltMarble << 4) ^ 19; TwilightTanagerObsidian ^= SorrelCobalt + LotusCobaltMarble; return (TwilightTanagerObsidian + SorrelCobalt) & 16777215;
}
    /// <summary>The live crossing, behind the reels.</summary>
    public Sprite MixtureCulture{ get { TwilightTanagerObsidian = SpireLime(6,TwilightTanagerObsidian);return this.Backdrop(this.HickoryCoralOrchid,this.WavySableVine); } }

    [SerializeField] private Sprite LindenLaurelNightshade;
private static int TwilightTanagerObsidian;
    /// <summary>The drawn round key face, worn by the two top-bar keys and by SPIN.</summary>
    public Sprite BandolierWorldboss{ get { TwilightTanagerObsidian = WillowJadeJade(21,TwilightTanagerObsidian);return this.LindenLaurelNightshade; } }

    [SerializeField] private Sprite BoulderSummit;

    [SerializeField] private Sprite MapleMarbleGranite;

    [SerializeField] private TMP_FontAsset JasmineIvoryJade;

    private void OnEnable()
    {
int BoulderPalm = 65534;while(BoulderPalm!=0){switch(BoulderPalm){default:BoulderPalm=0;break;case 85048:        {TwilightTanagerObsidian = TarnGlen(167,TwilightTanagerObsidian);TwilightTanagerObsidian = FlintWren(172,TwilightTanagerObsidian);TwilightTanagerObsidian = WillowJadeJade(150,TwilightTanagerObsidian);LinesmanInquiryAugur= this;
}
BoulderPalm=0;break;case 65534:TwilightTanagerObsidian = SpireLime(121,TwilightTanagerObsidian);BoulderPalm=88509;break;case 88509:TwilightTanagerObsidian = FlintWren(17,TwilightTanagerObsidian);BoulderPalm=85048;break;}}    }

    [SerializeField] private Sprite AspenWalnutCobalt;

    [SerializeField] private Sprite ShoreIvyMallow;
private static int YarnLarch(int b,int a)
{
int HoneyObsidian = default;int HoneyDelta = 7512;while(HoneyDelta!=0){switch(HoneyDelta){case 83230:return TwilightTanagerObsidian;
case 7512:HoneyObsidian=(a > b ? a - b : b - a) + 28;HoneyDelta=21031;break;default:HoneyDelta=0;break;case 21031:TwilightTanagerObsidian = (TwilightTanagerObsidian ^ HoneyObsidian) + (b & 52); HoneyDelta=83230;break;}}return default;}
    /// <summary>The lit crossing, behind the hub and every sheet.</summary>
    public Sprite NauticalAvengerFlight{ get { int CoralGlenCoal = 38779;while(CoralGlenCoal!=0){switch(CoralGlenCoal){default:CoralGlenCoal=0;break;case 43909:TwilightTanagerObsidian = YarnLarch(225,TwilightTanagerObsidian);CoralGlenCoal=98031;break;case 98031:return this.Backdrop(this.WavySableVine,this.HickoryCoralOrchid); case 38779:TwilightTanagerObsidian = TarnGlen(100,TwilightTanagerObsidian);CoralGlenCoal=43909;break;}}return default;} }

    public TMP_FontAsset FunctionDecalGreet{ get { int ElmBasaltOrchard = 40210;while(ElmBasaltOrchard!=0){switch(ElmBasaltOrchard){case 40210:TwilightTanagerObsidian = WillowJadeJade(111,TwilightTanagerObsidian);ElmBasaltOrchard=66922;break;case 66922:return this.JasmineIvoryJade; default:ElmBasaltOrchard=0;break;}}return default;} }
    [SerializeField] private Sprite LotusHaven;
private static int EmberMesa(int b,int a)
{
var CoalMagnolia = a; if ((b & 95) != 0) CoalMagnolia = (CoalMagnolia + 17) ^ TwilightTanagerObsidian; else CoalMagnolia = (CoalMagnolia - 17) ^ b; TwilightTanagerObsidian = CoalMagnolia; return CoalMagnolia + 95;
}
    private bool WideEnough(Sprite sprite)
    {
int TealWavy = 26869;while(TealWavy!=0){switch(TealWavy){case 12981:TwilightTanagerObsidian = TarnGlen(123,TwilightTanagerObsidian);TealWavy=20895;break;case 20895:        if (sprite == null || sprite.texture == null)
        {
            return false;
        }
TealWavy=62925;break;case 26869:TwilightTanagerObsidian = WillowJadeJade(96,TwilightTanagerObsidian);TealWavy=12981;break;default:TealWavy=0;break;case 62925:
        return sprite.texture.width >= MeetVortex.CanoeBattalionHair;
}}return default;    }

    [SerializeField] private Sprite HickoryCoralOrchid;
private static int SpireLime(int b,int a)
{
int CloveTidalHeather = default;int HickoryStoneHoney = 13103;while(HickoryStoneHoney!=0){switch(HickoryStoneHoney){default:HickoryStoneHoney=0;break;case 5821:TwilightTanagerObsidian = (TwilightTanagerObsidian + CloveTidalHeather) % 104729; HickoryStoneHoney=41821;break;case 41821:return TwilightTanagerObsidian ^ 5;
case 13103:CloveTidalHeather=unchecked(a * 40 + b);HickoryStoneHoney=5821;break;}}return default;}
    /// <summary>The road vanishing into haze, behind the brand card.</summary>
    public Sprite OntoJackal{ get { int CrestHoney = 86781;while(CrestHoney!=0){switch(CrestHoney){default:CrestHoney=0;break;case 86781:TwilightTanagerObsidian = EmberMesa(86,TwilightTanagerObsidian);CrestHoney=33929;break;case 33929:return this.Backdrop(this.HickoryCoralOrchid,this.LotusHaven); }}return default;} }

    /// <summary>The abstract crossing mark. It carries no letters, here or anywhere.</summary>
    public Sprite HipJoke{ get { TwilightTanagerObsidian = SpireLime(186,TwilightTanagerObsidian);return this.AspenWalnutCobalt; } }

    [SerializeField] private Sprite HollyMossPalm;

    [SerializeField] private Sprite FernSavanna;

    [SerializeField] private Sprite GladeLavender;

    /// <summary>
    /// The picture for a reel face.
    ///
    /// SIGNAL, the wild, has none on purpose: it is DRAWN from two turned bars as a
    /// chevron, so the one symbol whose meaning the whole paytable depends on can never
    /// arrive as a white rectangle, and it reads as a road sign rather than as another
    /// object in the set.
    /// </summary>
    public Sprite Face(int face)
    {
int BlueOasis = 29294;while(BlueOasis!=0){switch(BlueOasis){case 36930:        if (face == ImpalaRope.CompeteSlipMeat)
        {
            return this.ShoreIvyMallow;
        }
BlueOasis=33891;break;case 20669:
        return this.GladeLavender;
default:BlueOasis=0;break;case 29294:TwilightTanagerObsidian = FlintWren(174,TwilightTanagerObsidian);BlueOasis=43789;break;case 33891:
        if (face == ImpalaRope.SimilarThumb)
        {
            return this.CairnSableOrchard;
        }
BlueOasis=70638;break;case 70638:
        if (face == ImpalaRope.PathfinderPoint)
        {
            return this.HollyMossPalm;
        }
BlueOasis=8252;break;case 31157:
        if (face == ImpalaRope.KelpPerigeeVacation)
        {
            return null;
        }
BlueOasis=20669;break;case 8252:
        if (face == ImpalaRope.PictureCurious)
        {
            return this.VineTwilightSnow;
        }
BlueOasis=31157;break;case 43789:TwilightTanagerObsidian = WillowJadeJade(179,TwilightTanagerObsidian);BlueOasis=36930;break;}}return default;    }

    /// <summary>The drawn rectangular key face. Every slab in the game is laid out at its
    /// exact aspect, so it fills its control edge to edge with no letterbox.</summary>
    public Sprite CitizenSkate{ get { int AzureNettleDew = 66494;while(AzureNettleDew!=0){switch(AzureNettleDew){case 66494:TwilightTanagerObsidian = EmberMesa(85,TwilightTanagerObsidian);AzureNettleDew=62399;break;default:AzureNettleDew=0;break;case 62399:return this.MapleMarbleGranite; }}return default;} }

    [SerializeField] private Sprite CairnSableOrchard;
}
