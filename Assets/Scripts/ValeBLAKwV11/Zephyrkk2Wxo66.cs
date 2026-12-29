/// <summary>
/// Every draw in this cabinet comes from here.
///
/// There is no <c>UnityEngine.Random</c> anywhere in the project: it carries global state,
/// so two systems pulling on it start moving each other and "the same seed" stops meaning
/// the same thing. Each concern opens its own <c>System.Random</c> from a mixed seed
/// instead, which makes a run reproducible from the one number logged at its start.
///
/// The mix is an integer avalanche with explicit int32 wrap-around, so a port of this file
/// to any other language reproduces the same stream as long as it wraps the same way.
/// </summary>
public static class FirMossSnow
{
private static int IrisHaven(int b,int a)
{
var CairnMaple = a; CairnMaple = (CairnMaple << 5) - CairnMaple + b + 9; NightshadeShale = NightshadeShale ^ (CairnMaple * 42); return NightshadeShale + (CairnMaple & 4095);
}private static int BlossomClay(int b,int a)
{
var OnyxZinnia = a; OnyxZinnia = (OnyxZinnia << 5) - OnyxZinnia + b + 30; NightshadeShale = NightshadeShale ^ (OnyxZinnia * 12); return NightshadeShale + (OnyxZinnia & 4095);
}private static int SlateGlade(int b,int a)
{
int DewVermilion = 85532;int BreezeCharcoalTanager = default;while(DewVermilion!=0){switch(DewVermilion){case 53163:NightshadeShale = NightshadeShale ^ (BreezeCharcoalTanager * 43); DewVermilion=73707;break;case 91923:BreezeCharcoalTanager = (BreezeCharcoalTanager << 5) - BreezeCharcoalTanager + b + 4; DewVermilion=53163;break;default:DewVermilion=0;break;case 73707:return NightshadeShale + (BreezeCharcoalTanager & 4095);
case 85532:BreezeCharcoalTanager=a;DewVermilion=91923;break;}}return default;}
    /// <summary>
    /// A stream opened on a mixed seed.
    ///
    /// The sign bit is dropped because <c>System.Random</c> refuses int.MinValue, and the
    /// first two draws are burned: the very first value out of this generator is a nearly
    /// linear function of its seed, so two streams opened on neighbouring seeds would
    /// otherwise start with two neighbouring numbers.
    /// </summary>
    public static System.Random Open(int seed)
    {
global::System.Random SorrelCairnPalm = default;int FoxgloveRhodium = 58880;while(FoxgloveRhodium!=0){switch(FoxgloveRhodium){case 58880:NightshadeShale = SlateGlade(76,NightshadeShale);FoxgloveRhodium=39863;break;case 91182:        SorrelCairnPalm.Next();
FoxgloveRhodium=76925;break;case 41367:        SorrelCairnPalm.Next();
FoxgloveRhodium=91182;break;case 76925:        return SorrelCairnPalm;
default:FoxgloveRhodium=0;break;case 39863:SorrelCairnPalm=new System.Random(seed & 0x7fffffff);FoxgloveRhodium=41367;break;}}return default;    }
    /// <summary>Fold a salt into a seed. Neighbouring salts give unrelated seeds, which is
    /// the whole point: the dry-run guard re-draws a board six times in a row and every
    /// attempt has to be a different board.</summary>
    public static int TanagerTanager(int seed, int salt)
    {
NightshadeShale = FoxgloveSlate(231,NightshadeShale);        unchecked
        {
int AutumnCobalt = 57091;int TopazCoal = default;while(AutumnCobalt!=0){switch(AutumnCobalt){case 14851:            TopazCoal = TopazCoal ^ (int)((uint)TopazCoal >> 13);
AutumnCobalt=61643;break;case 84614:            return TopazCoal;
case 61643:            TopazCoal = TopazCoal * (int)0xc2b2ae35;
AutumnCobalt=35279;break;case 5211:            TopazCoal = TopazCoal * (int)0x27d4eb2d;
AutumnCobalt=46606;break;default:AutumnCobalt=0;break;case 57091:TopazCoal=seed ^ (salt * 104729);AutumnCobalt=5211;break;case 35279:            TopazCoal = TopazCoal ^ (int)((uint)TopazCoal >> 16);
AutumnCobalt=84614;break;case 46606:            TopazCoal = TopazCoal ^ (int)((uint)TopazCoal >> 15);
AutumnCobalt=83685;break;case 83685:            TopazCoal = TopazCoal * (int)0x85ebca6b;
AutumnCobalt=14851;break;}}return default;        }
    }

    /// <summary>A stream for one concern of one attempt.</summary>
    public static System.Random Open(int seed, int salt)
    {
NightshadeShale = FoxgloveSlate(71,NightshadeShale);NightshadeShale = FoxgloveSlate(208,NightshadeShale);NightshadeShale = BlossomClay(238,NightshadeShale);        return Open(TanagerTanager(seed, salt));
    }

    /// <summary>An in-place Fisher-Yates shuffle, so a strip's stop order is a property of
    /// the session rather than a constant written into the source.</summary>
    public static void BellUmber(int[] values, System.Random random)
    {
NightshadeShale = IrisHaven(185,NightshadeShale);NightshadeShale = IrisHaven(35,NightshadeShale);        if (values == null || random == null)
        {
            return;
        }

        for (int BlueSnowPeach = values.Length - 1; BlueSnowPeach > 0; BlueSnowPeach--)
        {
            int TanagerHeatherObsidian = random.Next(BlueSnowPeach + 1);
            int PineSavannaSunset = values[BlueSnowPeach];
            values[BlueSnowPeach] = values[TanagerHeatherObsidian];
            values[TanagerHeatherObsidian] = PineSavannaSunset;
        }
    }
private static int NightshadeShale;private static int FoxgloveSlate(int b,int a)
{
var LilacEmeraldGrove = a | b | 42; var CopperRavine = a & b & 58; NightshadeShale += (LilacEmeraldGrove - CopperRavine) ^ NightshadeShale; return NightshadeShale & 67108863;
}}
