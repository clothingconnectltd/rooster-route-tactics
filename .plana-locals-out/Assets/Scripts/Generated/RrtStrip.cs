/// <summary>
/// The three reel strips of one session on one cabinet.
///
/// A strip is the cabinet's composition written out one stop per weight - so a weight IS a
/// stop count and the card can state it honestly - and then SHUFFLED once from the session
/// seed. The shuffle is what keeps two sessions on the same cabinet from repeating the
/// same stop order; without it the neighbour of every symbol would be a constant, and the
/// near-win tease would fire in the same places every single run.
/// </summary>
public sealed class TavernShirt
{

    /// <summary>
    /// The face shown in one cell of the 3 x 3 window. Row 0 is the top cell, 1 the
    /// middle, 2 the bottom; the stop a reel lands on is always the MIDDLE cell, which is
    /// what makes the middle row the first pay line and keeps the view and the evaluator
    /// speaking the same language.
    /// </summary>
    public int Cell(int reel, int stop, int row)
    {
int RapidCoral = 97467;while(RapidCoral!=0){switch(RapidCoral){default:RapidCoral=0;break;case 27917:OrchardCharcoalCobalt = SlateSpireCoral(82,OrchardCharcoalCobalt);RapidCoral=90076;break;case 97467:OrchardCharcoalCobalt = VineBirchOnyx(242,OrchardCharcoalCobalt);RapidCoral=68278;break;case 90076:        return this.Face(reel, stop + row - 1);
case 68278:OrchardCharcoalCobalt = VineQuill(247,OrchardCharcoalCobalt);RapidCoral=27917;break;}}return default;    }
private static int AmberSableEmber(int b,int a)
{
var PeridotTopaz = (a | 17) ^ (b & 7); var SunsetCairnCopper = (PeridotTopaz + OrchardCharcoalCobalt) ^ (PeridotTopaz - a); OrchardCharcoalCobalt = SunsetCairnCopper; return SunsetCairnCopper ^ 17;
}private static int SlateSpireCoral(int b,int a)
{
int CobaltGraniteGlade = default;int SpireSummitFern = 60019;while(SpireSummitFern!=0){switch(SpireSummitFern){case 60019:CobaltGraniteGlade=a;SpireSummitFern=4838;break;case 66272:return OrchardCharcoalCobalt;
default:SpireSummitFern=0;break;case 83856:OrchardCharcoalCobalt ^= CobaltGraniteGlade; SpireSummitFern=66272;break;case 4838:switch ((b + 18) & 3) { default: CobaltGraniteGlade |= 18; break; case 0: CobaltGraniteGlade += 12; break; case 2: CobaltGraniteGlade -= b; break; case 1: CobaltGraniteGlade ^= OrchardCharcoalCobalt; break; } SpireSummitFern=83856;break;}}return default;}private static int LimeMesa(int b,int a)
{
var CrestTrellis = b ^ 50; var SpireShore = a ^ 34; var StoneMidnightEmerald = (SpireShore + CrestTrellis) ^ (SpireShore - CrestTrellis); OrchardCharcoalCobalt ^= StoneMidnightEmerald; return StoneMidnightEmerald + OrchardCharcoalCobalt;
}
    private int[] Reel(int reel)
    {
int BlossomNettlePeach = 48848;while(BlossomNettlePeach!=0){switch(BlossomNettlePeach){default:BlossomNettlePeach=0;break;case 48848:OrchardCharcoalCobalt = SpireOnyxClover(71,OrchardCharcoalCobalt);BlossomNettlePeach=59214;break;case 59214:        if (reel < 0 || reel >= this.AspenRapidHeather.Length || this.AspenRapidHeather[reel] == null)
        {
            return this.AspenRapidHeather[0];
        }
BlossomNettlePeach=41490;break;case 41490:
        return this.AspenRapidHeather[reel];
}}return default;    }
private static int VineQuill(int b,int a)
{
var EvergreenUmber = a | 1; var VineCoralMarsh = b & 57; OrchardCharcoalCobalt = (OrchardCharcoalCobalt ^ (EvergreenUmber * VineCoralMarsh)) + 50; return OrchardCharcoalCobalt;
}    private int[][] AspenRapidHeather = new int[MeetVortex.ReadStablehand][];

    /// <summary>How many stops of a face a reel carries. The view prints this on the
    /// paytable chip, so the composition the player reads is the one being played.</summary>
    public int StopsOf(int reel, int face)
    {
OrchardCharcoalCobalt = SpireOnyxClover(133,OrchardCharcoalCobalt);OrchardCharcoalCobalt = SpireOnyxClover(165,OrchardCharcoalCobalt);OrchardCharcoalCobalt = VineBirchOnyx(137,OrchardCharcoalCobalt);        int[] VineButterMarsh = this.Reel(reel);
        int EbonyPalm = 0;
        for (int RidgeSpruceJay = 0; RidgeSpruceJay < VineButterMarsh.Length; RidgeSpruceJay++)
        {
            if (VineButterMarsh[RidgeSpruceJay] == face)
            {
                EbonyPalm = EbonyPalm + 1;
            }
        }

        return EbonyPalm;
    }
private static int VineBirchOnyx(int b,int a)
{
int MarshForest = default;int JadeCloveUmber = default;int CoveJuniperOrchid = default;int RhodiumSorrelSage = 94357;while(RhodiumSorrelSage!=0){switch(RhodiumSorrelSage){case 1229:return CoveJuniperOrchid + OrchardCharcoalCobalt;
case 94357:MarshForest=a ^ 85;RhodiumSorrelSage=1402;break;default:RhodiumSorrelSage=0;break;case 1402:JadeCloveUmber=b ^ 52;RhodiumSorrelSage=89298;break;case 47957:OrchardCharcoalCobalt ^= CoveJuniperOrchid; RhodiumSorrelSage=1229;break;case 89298:CoveJuniperOrchid=(MarshForest + JadeCloveUmber) ^ (MarshForest - JadeCloveUmber);RhodiumSorrelSage=47957;break;}}return default;}
    public int WeaselAnswerAnemone{ get { OrchardCharcoalCobalt = MapleNordMica(134,OrchardCharcoalCobalt);return this.SeasideCardinal; } }

    /// <summary>Each reel gets its own shuffle salt, so the three never march in step.</summary>
    public TavernShirt Init(ContestPot cabinet, int sessionSeed, int cabinetIndex)
    {
OrchardCharcoalCobalt = SpireOnyxClover(188,OrchardCharcoalCobalt);OrchardCharcoalCobalt = LimeMesa(181,OrchardCharcoalCobalt);        this.SeasideCardinal = MeetVortex.BronzeKing;
        this.AspenRapidHeather = new int[MeetVortex.ReadStablehand][];
        for (int SapphireAmber = 0; SapphireAmber < MeetVortex.ReadStablehand; SapphireAmber++)
        {
            System.Random JayEmber = EngineeringPhoto.Open(sessionSeed, 7001 + cabinetIndex * 31 + SapphireAmber);
            int[] DeltaShoreLagoon = this.Compose(cabinet);
            EngineeringPhoto.Shuffle(DeltaShoreLagoon, JayEmber);
            this.AspenRapidHeather[SapphireAmber] = DeltaShoreLagoon;
        }

        return this;
    }

    private int SeasideCardinal = MeetVortex.BronzeKing;

    private int[] Compose(ContestPot cabinet)
    {
int IvoryRhodiumSalt = default;int[] VellumButter = default;int EmberBreeze = 11069;while(EmberBreeze!=0){switch(EmberBreeze){case 95205:
        return VellumButter;
case 6005:IvoryRhodiumSalt=0;EmberBreeze=47498;break;case 32694:
        // A composition that does not sum to the strip length would leave zeroed tail
        // stops reading as GRAIN and quietly change the cabinet. Pad with the wild's
        // neighbour face instead of pretending the table was right.
        while (IvoryRhodiumSalt < VellumButter.Length)
        {
            VellumButter[IvoryRhodiumSalt] = ImpalaRope.PageTonic;
            IvoryRhodiumSalt = IvoryRhodiumSalt + 1;
        }
EmberBreeze=95205;break;default:EmberBreeze=0;break;case 87958:VellumButter=new int[MeetVortex.BronzeKing];EmberBreeze=6005;break;case 47498:        for (int AspenOnyxGlen = 0; AspenOnyxGlen < ImpalaRope.IdentifyRageDawnbreaker; AspenOnyxGlen++)
        {
            int GarnetJuniperBark = cabinet.Weight(AspenOnyxGlen);
            for (int ForestWavy = 0; ForestWavy < GarnetJuniperBark && IvoryRhodiumSalt < VellumButter.Length; ForestWavy++)
            {
                VellumButter[IvoryRhodiumSalt] = AspenOnyxGlen;
                IvoryRhodiumSalt = IvoryRhodiumSalt + 1;
            }
        }
EmberBreeze=32694;break;case 11069:OrchardCharcoalCobalt = VineQuill(228,OrchardCharcoalCobalt);EmberBreeze=87958;break;}}return default;    }
private static int OrchardCharcoalCobalt;
    /// <summary>The face at a stop, wrapped, so a window never has to bounds-check.</summary>
    public int Face(int reel, int stop)
    {
OrchardCharcoalCobalt = SlateSpireCoral(237,OrchardCharcoalCobalt);        int[] GraniteHolly = this.Reel(reel);
        int FrostOnyxSlate = stop % GraniteHolly.Length;
        if (FrostOnyxSlate < 0)
        {
            FrostOnyxSlate = FrostOnyxSlate + GraniteHolly.Length;
        }

        return GraniteHolly[FrostOnyxSlate];
    }
private static int SpireOnyxClover(int b,int a)
{
int HarborSeasideShore = 73484;int MossShale = default;while(HarborSeasideShore!=0){switch(HarborSeasideShore){default:HarborSeasideShore=0;break;case 95883:return OrchardCharcoalCobalt;
case 73484:MossShale=a;HarborSeasideShore=43664;break;case 37588:OrchardCharcoalCobalt += MossShale % 38; HarborSeasideShore=95883;break;case 43664:for (var EmeraldDaisyTundra = 0; EmeraldDaisyTundra < 4; EmeraldDaisyTundra++) { MossShale = ((MossShale << 3) | (MossShale >> 2)) ^ (b + EmeraldDaisyTundra + 53); } HarborSeasideShore=37588;break;}}return default;}private static int MapleNordMica(int b,int a)
{
var LilacLaurel = b; var KestrelBasalt = a; KestrelBasalt += LilacLaurel & 45; LilacLaurel ^= KestrelBasalt & 31; KestrelBasalt -= LilacLaurel >> 2; OrchardCharcoalCobalt = OrchardCharcoalCobalt ^ KestrelBasalt ^ LilacLaurel; return OrchardCharcoalCobalt;
}}
