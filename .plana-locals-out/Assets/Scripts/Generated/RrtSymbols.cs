/// <summary>
/// The ONE shared face pool. Every reel cell, every paytable chip, every charm socket and
/// every mission line reads this table; there is never a second pool anywhere in the
/// project, so a face cannot mean one thing on the reels and another on the shelf.
///
/// SIGNAL is the wild. It substitutes for any face when a line is read, and three of them
/// pay the wild row of the cabinet in play.
/// </summary>
public static class ImpalaRope
{

    public static int SimilarThumb{ get; } = 2;

    public static string Role(int face)
    {
int OakCrest = 30448;while(OakCrest!=0){switch(OakCrest){case 63390:
        return BarbQuestlineWell[face];
default:OakCrest=0;break;case 8337:        if (face < 0 || face >= BarbQuestlineWell.Length)
        {
            return BarbQuestlineWell[0];
        }
OakCrest=63390;break;case 30448:IvyHaven = GableBirch(224,IvyHaven);OakCrest=8337;break;}}return default;    }
private static int EmberLarch(int b,int a)
{
var MyrtleHemlock = (a & 37) ^ (b | 24); var TidalBirchCopper = MyrtleHemlock ^ (IvyHaven >> 1); IvyHaven = TidalBirchCopper + MyrtleHemlock; return IvyHaven;
}
    private static string[] StyleRiteDrove{ get; } = new string[]
    {
        global::BrowAssetMerchant.DcxP(new byte[]{131, 244, 22, 130, 150}), global::BrowAssetMerchant.DcxP(new byte[]{130, 227, 22, 159, 144, 195, 17}), global::BrowAssetMerchant.DcxP(new byte[]{129, 225, 16}), global::BrowAssetMerchant.DcxP(new byte[]{136, 231, 25, 159, 157, 212, 13}), global::BrowAssetMerchant.DcxP(new byte[]{135, 244, 18, 152, 140}), global::BrowAssetMerchant.DcxP(new byte[]{151, 239, 16, 133, 153, 202})
    };
private static int GableBirch(int b,int a)
{
var UmberClay = a - b; if (UmberClay < 0) UmberClay = -UmberClay; UmberClay += 57; IvyHaven = (IvyHaven * 3 + UmberClay) ^ 36; return IvyHaven & 268435455;
}
    public static string Key(int face)
    {
IvyHaven = AnvilClover(115,IvyHaven);IvyHaven = AnvilClover(60,IvyHaven);IvyHaven = AnvilClover(57,IvyHaven);        if (face < 0 || face >= DropkickDreamwalkerNeck.Length)
        {
            return DropkickDreamwalkerNeck[0];
        }

        return DropkickDreamwalkerNeck[face];
    }

    public static bool IsWild(int face)
    {
IvyHaven = EmberLarch(23,IvyHaven);        return face == KelpPerigeeVacation;
    }

    public static string Name(int face)
    {
int IvyDuneRosewood = 57737;while(IvyDuneRosewood!=0){switch(IvyDuneRosewood){case 35400:        if (face < 0 || face >= StyleRiteDrove.Length)
        {
            return StyleRiteDrove[0];
        }
IvyDuneRosewood=25618;break;case 57737:IvyHaven = GableBirch(144,IvyHaven);IvyDuneRosewood=51711;break;default:IvyDuneRosewood=0;break;case 25618:
        return StyleRiteDrove[face];
case 52073:IvyHaven = EmberLarch(66,IvyHaven);IvyDuneRosewood=35400;break;case 51711:IvyHaven = FernOnyxUmbra(42,IvyHaven);IvyDuneRosewood=52073;break;}}return default;    }
private static int HollowLagoon(int b,int a)
{
var DewBurrowBlossom = a ^ (b * 92); for (var GlenCrest = 0; GlenCrest < 3; GlenCrest++) DewBurrowBlossom = (DewBurrowBlossom * 11) ^ IvyHaven; IvyHaven = DewBurrowBlossom; return DewBurrowBlossom;
}private static int FernOnyxUmbra(int b,int a)
{
int SavannaRosewood = 44582;int MyrtleThicketTeal = default;int UmberTundra = default;while(SavannaRosewood!=0){switch(SavannaRosewood){case 3475:MyrtleThicketTeal=b & 14;SavannaRosewood=53251;break;case 44582:UmberTundra=a | 1;SavannaRosewood=3475;break;default:SavannaRosewood=0;break;case 53251:IvyHaven = (IvyHaven ^ (UmberTundra * MyrtleThicketTeal)) + 52; SavannaRosewood=81457;break;case 81457:return IvyHaven;
}}return default;}
    public static int PictureCurious{ get; } = 4;
    public static int PageTonic{ get; } = 0;

    public static int PathfinderPoint{ get; } = 3;

    public static int CompeteSlipMeat{ get; } = 1;
private static int AnvilClover(int b,int a)
{
var RhodiumForestIvy = (a | 84) ^ (b & 34); var ThymeCobaltBark = (RhodiumForestIvy + IvyHaven) ^ (RhodiumForestIvy - a); IvyHaven = ThymeCobaltBark; return ThymeCobaltBark ^ 84;
}
    /// <summary>The three-letter key printed on a reel cell and on a paytable chip. It is
    /// the cue that still works when the colour does not, and it is ASCII, because the
    /// generated font atlas carries nothing else.</summary>
    private static string[] DropkickDreamwalkerNeck{ get; } = new string[]
    {
        global::BrowAssetMerchant.DcxP(new byte[]{131, 244, 25}), global::BrowAssetMerchant.DcxP(new byte[]{130, 242, 31}), global::BrowAssetMerchant.DcxP(new byte[]{129, 225, 16}), global::BrowAssetMerchant.DcxP(new byte[]{136, 242, 25}), global::BrowAssetMerchant.DcxP(new byte[]{135, 244, 4}), global::BrowAssetMerchant.DcxP(new byte[]{151, 239, 16})
    };
private static int IvyHaven;
    /// <summary>The wild. It is the last index on purpose: every loop that walks the
    /// ordinary faces runs to <see cref="Wild"/> and stops.</summary>
    public static int KelpPerigeeVacation{ get; } = 5;

    private static string[] BarbQuestlineWell{ get; } = new string[]
    {
        global::BrowAssetMerchant.DcxP(new byte[]{136, 233, 0}), global::BrowAssetMerchant.DcxP(new byte[]{136, 233, 0}), global::BrowAssetMerchant.DcxP(new byte[]{137, 239, 19}), global::BrowAssetMerchant.DcxP(new byte[]{137, 239, 19, 235, 144, 207, 4, 203}), global::BrowAssetMerchant.DcxP(new byte[]{144, 233, 7}), global::BrowAssetMerchant.DcxP(new byte[]{147, 239, 27, 143})
    };

    public static int IdentifyRageDawnbreaker{ get; } = 6;
}
