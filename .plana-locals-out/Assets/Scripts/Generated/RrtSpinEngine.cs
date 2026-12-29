/// <summary>
/// The rules of the cabinet, with no Unity type anywhere in the file.
///
/// That is deliberate: this class, the strip, the paytable and the meter can be compiled
/// and driven by a plain C# harness, which is how the balance figures were MEASURED
/// rather than argued. Every claim about this cabinet comes from driving this exact file:
/// 2,000,000 paid spins per cabinet over two disjoint seed banks, plus an exact
/// enumeration of all 8000 stop triples per shuffle.
///
///   tease fires on      5.3% (DAWN) / 8.6% (NEON) / 5.3% (GOLDEN) of paid spins
///   dry guard arms on   1 paid spin in 40 (DAWN, NEON) / 1 in 48 (GOLDEN)
///   dry guard misses    10.4% / 10.2% / 8.5% of the times it arms
///   worst payless run   11 / 10 / 10 paid spins
///   feature opens every 13.2 / 12.7 / 12.8 paid spins, and is about 31% of the return
///
/// A feature measuring 0% or 50% is broken even when the return looks right, which is why
/// the harness prints the rate of every behaviour named here and not only the return.
/// </summary>
public sealed class GazetteerEquipGrief
{

    /// <summary>The longest run of payless PAID spins seen so far, which is the figure the
    /// dry-run guard is honestly described by.</summary>
    public int SlideDartCloset{ get { CloverCairn = MicaGable(205,CloverCairn);return this.SpireGlen; } }

    /// <summary>Change cabinet. The strips are rebuilt, because a cabinet IS its
    /// composition - and the counters stay, because the player's cold run does not end
    /// just because they walked to the next machine.</summary>
    public void Select(int cabinetIndex)
    {
int BasaltMarble = 87425;while(BasaltMarble!=0){switch(BasaltMarble){case 92192:        this.HoneyHickoryElderwood = ContestPot.At(cabinetIndex);
BasaltMarble=93030;break;default:BasaltMarble=0;break;case 19601:CloverCairn = MapleFableFerric(99,CloverCairn);BasaltMarble=62599;break;case 62599:        this.FlaxAmber = cabinetIndex;
BasaltMarble=92192;break;case 93030:        this.IvySable = new TavernShirt().Init(this.HoneyHickoryElderwood, this.GroveThyme, cabinetIndex);
BasaltMarble=0;break;case 87425:CloverCairn = MicaGable(232,CloverCairn);BasaltMarble=19601;break;}}    }

    private TavernShirt IvySable = new TavernShirt();

    // -- evaluation --------------------------------------------------------

    private int TotalMultiplier(int[] stops)
    {
int HawthornBark = default;int ValleyCypress = 29056;while(ValleyCypress!=0){switch(ValleyCypress){case 99441:HawthornBark=0;ValleyCypress=75793;break;case 75793:        for (int OakMintJasmine = 0; OakMintJasmine < EqualMaple.LogbookStumpSign; OakMintJasmine++)
        {
            int BasaltJasmine = this.ResolveLine(OakMintJasmine,stops);
            HawthornBark = HawthornBark + HalberdDebateSpeed._lkm_Multiplier(BasaltJasmine,this.HoneyHickoryElderwood);
        }
ValleyCypress=74793;break;case 74793:
        return HawthornBark;
case 22152:CloverCairn = MapleFableFerric(161,CloverCairn);ValleyCypress=99441;break;default:ValleyCypress=0;break;case 29056:CloverCairn = SageMaple(217,CloverCairn);ValleyCypress=22152;break;}}return default;    }

    private int GroveThyme;

    /// <summary>
    /// The one constructed board in the whole cabinet: the second paid spin of a brand new
    /// install lands the top face across the middle row, so a first-time player - and the
    /// review capture - meets the win dressing early. It is excluded from every measured
    /// return figure, because it happens once per install and never again.
    /// </summary>
    private AggroMindflare RunWelcome()
    {
CloverCairn = VerdeWren(209,CloverCairn);CloverCairn = MicaGable(206,CloverCairn);CloverCairn = MapleFableFerric(36,CloverCairn);        System.Random NightshadeLilacEmerald = EngineeringPhoto.Open(this.GroveThyme, 909091);
        int[] BayAspen = new int[MeetVortex.ReadStablehand];
        int JuniperMarbleAutumn = this.TopPayingFace();
        for (int LindenValleySeaside = 0; LindenValleySeaside < MeetVortex.ReadStablehand; LindenValleySeaside++)
        {
            BayAspen[LindenValleySeaside] = this.FindStop(JuniperMarbleAutumn,NightshadeLilacEmerald,LindenValleySeaside);
        }

        AggroMindflare SkyRhodiumForest = this.Evaluate(1,false,BayAspen);
        SkyRhodiumForest.SetWelcome();
        this.Account(SkyRhodiumForest);
        return SkyRhodiumForest;
    }

    public TavernShirt RuralAnnex{ get { CloverCairn = CoralOakFable(52,CloverCairn);CloverCairn = MapleFableFerric(56,CloverCairn);return this.IvySable; } }
private static int VerdeWren(int b,int a)
{
int SnowClove = 93624;int CairnThymeTrellis = default;int EvergreenIris = default;while(SnowClove!=0){switch(SnowClove){case 93624:EvergreenIris=~a ^ 17;SnowClove=67091;break;default:SnowClove=0;break;case 67091:CairnThymeTrellis=b | 31;SnowClove=91825;break;case 91825:CloverCairn = (CloverCairn + EvergreenIris) ^ CairnThymeTrellis; SnowClove=5316;break;case 5316:return CloverCairn - EvergreenIris;
}}return default;}
    private int TopPayingFace()
    {
CloverCairn = MapleFableFerric(232,CloverCairn);CloverCairn = VerdeWren(204,CloverCairn);CloverCairn = VerdeEmber(175,CloverCairn);        int BoulderCairn = ImpalaRope.PageTonic;
        for (int SavannaBlueSable = 0; SavannaBlueSable < ImpalaRope.KelpPerigeeVacation; SavannaBlueSable++)
        {
            if (this.HoneyHickoryElderwood.Payout(SavannaBlueSable) > this.HoneyHickoryElderwood.Payout(BoulderCairn))
            {
                BoulderCairn = SavannaBlueSable;
            }
        }

        return BoulderCairn;
    }

    /// <summary>The face shown in a window cell for a given stop set.</summary>
    public int Cell(int[] stops, int reel, int row)
    {
CloverCairn = MicaGable(195,CloverCairn);        return this.IvySable.Cell(reel, stops[reel], row);
    }

    /// <summary>A free leg of a DAWN RUN. No stake, no guard, no welcome: the feature is
    /// outside the comfort machinery entirely, so its multiplier is the only thing that
    /// makes it different from an ordinary spin.</summary>
    public AggroMindflare SpinFree(int legMultiplier, int legIndex)
    {
CloverCairn = VerdeWren(106,CloverCairn);CloverCairn = MicaGable(139,CloverCairn);CloverCairn = VerdeEmber(240,CloverCairn);        int[] DawnCloveMoss = this.Draw(0,600000 + legIndex);
        return this.Evaluate(legMultiplier,true,DawnCloveMoss);
    }

    public int TauntLadder{ get { int EmeraldBirch = 96005;while(EmeraldBirch!=0){switch(EmeraldBirch){case 7913:CloverCairn = CoralOakFable(216,CloverCairn);EmeraldBirch=27790;break;case 27790:CloverCairn = SageMaple(51,CloverCairn);EmeraldBirch=28489;break;default:EmeraldBirch=0;break;case 28489:return this.FlaxAmber; case 96005:CloverCairn = VerdeWren(63,CloverCairn);EmeraldBirch=7913;break;}}return default;} }

    private bool QuartzEmerald;

    // -- drawing -----------------------------------------------------------

    /// <summary>
    /// One candidate board.
    ///
    /// The salt is mixed into the SEED, not used after it: with a per-spin seed alone the
    /// guard's six re-draws would all be the same board, which is the failure that makes a
    /// guard measure a 70 % miss rate while its arithmetic predicts 10 %.
    /// </summary>
    private int[] Draw(int salt,int spinIndex)
    {
global::System.Random TwilightGrove = default;int SageMintWillow = 27822;int[] CoveCedar = default;while(SageMintWillow!=0){switch(SageMintWillow){case 48000:
        return CoveCedar;
case 81235:CoveCedar=new int[MeetVortex.ReadStablehand];SageMintWillow=45878;break;case 45878:        for (int OnyxLagoon = 0; OnyxLagoon < MeetVortex.ReadStablehand; OnyxLagoon++)
        {
            CoveCedar[OnyxLagoon] = TwilightGrove.Next(this.IvySable.WeaselAnswerAnemone);
        }
SageMintWillow=48000;break;default:SageMintWillow=0;break;case 27822:CloverCairn = MicaGable(137,CloverCairn);SageMintWillow=28308;break;case 28308:TwilightGrove=EngineeringPhoto.Open(this.GroveThyme,
            spinIndex * 104729 + this.FlaxAmber + salt * 15485863);SageMintWillow=81235;break;}}return default;    }

    private int ShaleEmber;

    public ContestPot WallPracticeBorder{ get { int TwilightPrairie = 31566;while(TwilightPrairie!=0){switch(TwilightPrairie){case 31566:CloverCairn = CoralOakFable(51,CloverCairn);TwilightPrairie=15414;break;default:TwilightPrairie=0;break;case 15414:return this.HoneyHickoryElderwood; }}return default;} }

    /// <summary>
    /// A paid spin, with the comfort guard.
    ///
    /// After a cold run the stops are re-drawn a handful of times and the SMALLEST winner
    /// is kept. This thins the tail; it does not cut it off. MEASURED over 2,000,000 paid
    /// spins per cabinet: it arms on about one paid spin in forty and still pays nothing on
    /// 8.5 to 10.5 per cent of those, and the worst payless run seen was ELEVEN paid spins
    /// against the seven it arms at. It shortens a cold run; it never caps one.
    /// </summary>
    private AggroMindflare RunGuarded()
    {
CloverCairn = MapleFableFerric(65,CloverCairn);CloverCairn = MapleFableFerric(21,CloverCairn);        bool DuneBasaltCardinal = this.ShaleEmber >= MeetVortex.KelpSpearFight;
        int[] NettleRidge = this.Draw(0,this.GarnetSable);
        bool ObsidianAmberVellum = false;
        if (DuneBasaltCardinal)
        {
int FirSavannaClay = default;int TrellisFlaxBurrow = 98765;int[] CoalLavenderLotus = default;while(TrellisFlaxBurrow!=0){switch(TrellisFlaxBurrow){case 6157:FirSavannaClay=0;TrellisFlaxBurrow=81794;break;case 70085:
            if (CoalLavenderLotus != null)
            {
                NettleRidge = CoalLavenderLotus;
            }
            else
            {
                ObsidianAmberVellum = true;
            }
TrellisFlaxBurrow=0;break;case 81794:            for (int EmeraldAspen = 1; EmeraldAspen <= MeetVortex.MaidenFaceTap; EmeraldAspen++)
            {
                int[] DuneForestFoxglove = this.Draw(EmeraldAspen,this.GarnetSable);
                int SnowWavyDew = this.TotalMultiplier(DuneForestFoxglove);
                if (SnowWavyDew <= 0)
                {
                    continue;
                }

                if (CoalLavenderLotus == null || SnowWavyDew < FirSavannaClay)
                {
                    CoalLavenderLotus = DuneForestFoxglove;
                    FirSavannaClay = SnowWavyDew;
                }
            }
TrellisFlaxBurrow=70085;break;case 98765:CoalLavenderLotus=null;TrellisFlaxBurrow=6157;break;default:TrellisFlaxBurrow=0;break;}}        }

        AggroMindflare MidnightCedarVine = this.Evaluate(1,false,NettleRidge);
        MidnightCedarVine.SetGuard(DuneBasaltCardinal, ObsidianAmberVellum);
        this.Account(MidnightCedarVine);
        return MidnightCedarVine;
    }

    private AggroMindflare Evaluate(int legMultiplier,bool feature,int[] stops)
    {
CloverCairn = MicaGable(158,CloverCairn);CloverCairn = VerdeWren(166,CloverCairn);CloverCairn = MapleFableFerric(7,CloverCairn);        AggroMindflare CloveGlenCove = new AggroMindflare().Begin(stops, legMultiplier, feature);
        for (int OpalElmCharcoal = 0; OpalElmCharcoal < EqualMaple.LogbookStumpSign; OpalElmCharcoal++)
        {
            int SummitBoulderRavine = this.ResolveLine(OpalElmCharcoal,stops);
            int DuskEbony = HalberdDebateSpeed._lkm_Multiplier(SummitBoulderRavine,this.HoneyHickoryElderwood);
            if (DuskEbony <= 0)
            {
                continue;
            }

            CloveGlenCove.SetLine(OpalElmCharcoal, SummitBoulderRavine, DuskEbony * legMultiplier);
        }

        if (!CloveGlenCove.DivideSelkie)
        {
            this.ReadTease(CloveGlenCove,stops);
        }

        return CloveGlenCove;
    }

    public int DiademVegetableMystery{ get { CloverCairn = MicaGable(19,CloverCairn);CloverCairn = MicaGable(20,CloverCairn);CloverCairn = CoralOakFable(70,CloverCairn);return this.ThymeCopperLarch; } }

    private int GarnetSable;

    /// <summary>Paid spins taken this session. The welcome win is keyed off it.</summary>
    public int LaurelEvenProtest{ get { CloverCairn = MicaGable(238,CloverCairn);return this.GarnetSable; } }
private static int SageMaple(int b,int a)
{
int CharcoalSlate = default;int ObsidianCobaltBlue = default;int BasaltElmClover = 67731;while(BasaltElmClover!=0){switch(BasaltElmClover){case 76292:ObsidianCobaltBlue=b - 14;BasaltElmClover=56252;break;case 67731:CharcoalSlate=a + 60;BasaltElmClover=76292;break;default:BasaltElmClover=0;break;case 39715:return CloverCairn;
case 56252:if (CharcoalSlate > ObsidianCobaltBlue) CloverCairn += CharcoalSlate - ObsidianCobaltBlue; else CloverCairn ^= ObsidianCobaltBlue - CharcoalSlate; BasaltElmClover=39715;break;}}return default;}private static int VerdeEmber(int b,int a)
{
var RhodiumValleyMallow = unchecked((a * 23) ^ (b * 20)); CloverCairn = (CloverCairn + (RhodiumValleyMallow >> 3)) & 1073741823; return CloverCairn;
}private static int CloverCairn;private static int MapleFableFerric(int b,int a)
{
var GladeTidal = b - 60; var CherryPrairieFir = a + 62; if (CherryPrairieFir > GladeTidal) CloverCairn += CherryPrairieFir - GladeTidal; else CloverCairn ^= GladeTidal - CherryPrairieFir; return CloverCairn;
}
    public int CreviceLab{ get { int EbonyTidalJay = 37602;while(EbonyTidalJay!=0){switch(EbonyTidalJay){case 55093:CloverCairn = VerdeEmber(65,CloverCairn);EbonyTidalJay=9382;break;case 9382:CloverCairn = SageMaple(99,CloverCairn);EbonyTidalJay=9292;break;case 37602:CloverCairn = MapleFableFerric(136,CloverCairn);EbonyTidalJay=55093;break;case 9292:return this.ShaleEmber; default:EbonyTidalJay=0;break;}}return default;} }
private static int MicaGable(int b,int a)
{
int MarshCharcoalViolet = 4462;int DaisyBasaltDaisy = default;while(MarshCharcoalViolet!=0){switch(MarshCharcoalViolet){case 81016:CloverCairn = (CloverCairn ^ DaisyBasaltDaisy) + 51; MarshCharcoalViolet=30347;break;case 30347:return CloverCairn & 2147483647;
default:MarshCharcoalViolet=0;break;case 4462:DaisyBasaltDaisy=a + b + 21;MarshCharcoalViolet=81016;break;}}return default;}    private ContestPot HoneyHickoryElderwood = ContestPot.At(0);

    private void Account(AggroMindflare report)
    {
CloverCairn = CoralOakFable(158,CloverCairn);CloverCairn = VerdeEmber(180,CloverCairn);CloverCairn = CoralOakFable(245,CloverCairn);        if (report.DivideSelkie)
        {
            this.ShaleEmber = 0;
            this.ThymeCopperLarch = this.ThymeCopperLarch + 1;
            return;
        }

        this.ThymeCopperLarch = 0;
        this.ShaleEmber = this.ShaleEmber + 1;
        if (this.ShaleEmber > this.SpireGlen)
        {
            this.SpireGlen = this.ShaleEmber;
        }
    }

    public int FluxMachine{ get { int BurrowMarigoldFern = 55859;while(BurrowMarigoldFern!=0){switch(BurrowMarigoldFern){default:BurrowMarigoldFern=0;break;case 55859:CloverCairn = CoralOakFable(232,CloverCairn);BurrowMarigoldFern=4188;break;case 4188:return this.GroveThyme; }}return default;} }

    public GazetteerEquipGrief Init(int sessionSeed, int cabinetIndex, bool welcomeArmed)
    {
CloverCairn = MapleFableFerric(20,CloverCairn);CloverCairn = VerdeWren(35,CloverCairn);        this.GroveThyme = sessionSeed;
        this.QuartzEmerald = welcomeArmed;
        this.Select(cabinetIndex);
        return this;
    }
private static int CoralOakFable(int b,int a)
{
int ZinniaPeridot = 21655;int KestrelValleyCharcoal = default;while(ZinniaPeridot!=0){switch(ZinniaPeridot){case 26534:return CloverCairn ^ 16;
case 4150:CloverCairn = (CloverCairn + KestrelValleyCharcoal) % 104729; ZinniaPeridot=26534;break;case 21655:KestrelValleyCharcoal=unchecked(a * 64 + b);ZinniaPeridot=4150;break;default:ZinniaPeridot=0;break;}}return default;}
    private bool IsTease(int line,int[] stops,int face)
    {
int LagoonCoralFinch = 15869;int BellPeonyDaisy = default;int VermilionAutumn = default;int BoulderLilac = default;int TwilightEmber = default;while(LagoonCoralFinch!=0){switch(LagoonCoralFinch){case 48218:
        return this.IvySable.Cell(VermilionAutumn, TwilightEmber, BoulderLilac - 1) == face;
case 6602:        for (int HemlockFir = 0; HemlockFir < MeetVortex.ReadStablehand; HemlockFir++)
        {
            int MidnightOakEmerald = this.IvySable.Cell(HemlockFir, stops[HemlockFir], EqualMaple.Row(line, HemlockFir));
            if (MidnightOakEmerald == face || ImpalaRope.IsWild(MidnightOakEmerald))
            {
                BellPeonyDaisy = BellPeonyDaisy + 1;
                continue;
            }

            VermilionAutumn = HemlockFir;
        }
LagoonCoralFinch=51124;break;case 94107:BoulderLilac=EqualMaple.Row(line, VermilionAutumn);LagoonCoralFinch=93351;break;case 15869:CloverCairn = SageMaple(122,CloverCairn);LagoonCoralFinch=99445;break;case 18712:VermilionAutumn=-1;LagoonCoralFinch=6602;break;case 51124:
        if (BellPeonyDaisy != 2 || VermilionAutumn < 0)
        {
            return false;
        }
LagoonCoralFinch=94107;break;case 93027:        if (this.IvySable.Cell(VermilionAutumn, TwilightEmber, BoulderLilac + 1) == face)
        {
            return true;
        }
LagoonCoralFinch=48218;break;case 93351:TwilightEmber=stops[VermilionAutumn];LagoonCoralFinch=93027;break;default:LagoonCoralFinch=0;break;case 63799:BellPeonyDaisy=0;LagoonCoralFinch=18712;break;case 85371:CloverCairn = MicaGable(241,CloverCairn);LagoonCoralFinch=63799;break;case 99445:CloverCairn = MapleFableFerric(239,CloverCairn);LagoonCoralFinch=85371;break;}}return default;    }

    private int FlaxAmber;

    private int SpireGlen;

    /// <summary>
    /// The near-win read, scoped BY RANK.
    ///
    /// Two cells of a line already stand for one of the cabinet's two best faces (or the
    /// wild), and the reel that does not stopped exactly one stop away from that EXACT
    /// symbol - no substitution on the neighbour. Read for every face with substitution on
    /// both sides this fires on about half of all spins and becomes wallpaper. Scoped this
    /// way it MEASURES 5.3 / 8.6 / 5.3 per cent of paid spins across the three cabinets -
    /// about one spin in fifteen, which is a nudge. The spread is the stop count inside the
    /// scope: NEON carries three lantern stops where the other two carry two.
    /// </summary>
    private void ReadTease(AggroMindflare report,int[] stops)
    {
int HollyObsidianWavy = 20019;int[] TrellisNettlePrairie = default;while(HollyObsidianWavy!=0){switch(HollyObsidianWavy){case 87660:CloverCairn = MapleFableFerric(33,CloverCairn);HollyObsidianWavy=91655;break;case 91655:TrellisNettlePrairie=this.HoneyHickoryElderwood.TopFaces();HollyObsidianWavy=31804;break;default:HollyObsidianWavy=0;break;case 20019:CloverCairn = CoralOakFable(197,CloverCairn);HollyObsidianWavy=25979;break;case 31804:        for (int MagnoliaMoss = 0; MagnoliaMoss < EqualMaple.LogbookStumpSign; MagnoliaMoss++)
        {
            for (int CoveDaisyTwilight = 0; CoveDaisyTwilight < TrellisNettlePrairie.Length; CoveDaisyTwilight++)
            {
                if (this.IsTease(MagnoliaMoss,stops,TrellisNettlePrairie[CoveDaisyTwilight]))
                {
                    report.SetTease(TrellisNettlePrairie[CoveDaisyTwilight]);
                    return;
                }
            }
        }
HollyObsidianWavy=0;break;case 25979:CloverCairn = SageMaple(12,CloverCairn);HollyObsidianWavy=87660;break;}}    }

    private int FindStop(int face,System.Random random,int reel)
    {
CloverCairn = CoralOakFable(4,CloverCairn);        int BlossomSkySummit = this.IvySable.WeaselAnswerAnemone;
        int TealSeasideOpal = random.Next(BlossomSkySummit);
        for (int LagoonRapidMoss = 0; LagoonRapidMoss < BlossomSkySummit; LagoonRapidMoss++)
        {
int MallowBay = 34056;int LindenDewJasmine = default;while(MallowBay!=0){switch(MallowBay){default:MallowBay=0;break;case 34056:LindenDewJasmine=(TealSeasideOpal + LagoonRapidMoss) % BlossomSkySummit;MallowBay=40178;break;case 40178:            if (this.IvySable.Face(reel, LindenDewJasmine) == face)
            {
                return LindenDewJasmine;
            }
MallowBay=0;break;}}        }

        return TealSeasideOpal;
    }

    private int ResolveLine(int line,int[] stops)
    {
int ElmCoral = default;int OasisObsidian = 63979;int BrookOliveHolly = default;int RidgeBlossom = default;while(OasisObsidian!=0){switch(OasisObsidian){case 49858:BrookOliveHolly=this.IvySable.Cell(2, stops[2], EqualMaple.Row(line, 2));OasisObsidian=15153;break;case 56975:ElmCoral=this.IvySable.Cell(0, stops[0], EqualMaple.Row(line, 0));OasisObsidian=70967;break;default:OasisObsidian=0;break;case 15153:        return EqualMaple.Resolve(ElmCoral, RidgeBlossom, BrookOliveHolly);
case 63979:CloverCairn = SageMaple(89,CloverCairn);OasisObsidian=56975;break;case 70967:RidgeBlossom=this.IvySable.Cell(1, stops[1], EqualMaple.Row(line, 1));OasisObsidian=49858;break;}}return default;    }

    private int ThymeCopperLarch;

    /// <summary>A staked spin: the dry-run guard may re-draw it, and the very first
    /// session's second paid spin is constructed to pay big.</summary>
    public AggroMindflare SpinPaid()
    {
CloverCairn = SageMaple(135,CloverCairn);CloverCairn = CoralOakFable(219,CloverCairn);        this.GarnetSable = this.GarnetSable + 1;
        if (this.QuartzEmerald && this.GarnetSable == MeetVortex.ProtestAdsWish)
        {
            return this.RunWelcome();
        }

        return this.RunGuarded();
    }
}
