using UnityEngine;

/// <summary>
/// The colour table of the cabinet: a night crossing lit by neon. Near-black asphalt for
/// every ground, magenta for rims and the primary call to action, cyan for the second
/// voice, and amber reserved for one thing only - credits and anything that pays.
///
/// The palette is DARK, and that decides how text works. The whole app shares ONE font
/// material carrying ONE outline, and that outline is the Ink below, so every word in the
/// game is LIGHT and reads against it. A dark caption on a dark outline is a blot no
/// backing can rescue, which is why there is no dark text colour in this file at all:
/// TextMuted, the dimmest one shipped, still measures 5.8:1 against the outline.
///
/// Measured against the outline (WCAG, computed from the sRGB values below):
/// TextHi 17.8:1, TextBody 13.6:1, TextSoft 9.3:1, TextMuted 5.8:1, Amber 10.8:1,
/// Cyan 14.6:1, Positive 11.5:1, Magenta 5.2:1. Locked is a FILL only - against the
/// outline it measures under 2:1 and is never put under a glyph.
/// </summary>
public static class IvyGranite
{

    /// <summary>Neon magenta. Rims, the primary key, the live pay line.</summary>
    public static Color ArborHappenMuscle{ get; } = new Color(1f, 0f, 0.431373f, 1f);

    /// <summary>Amber. Credits, payouts, the feather meter, the feature frame. Nothing
    /// that is not a number the player earned is ever drawn in it.</summary>
    public static Color CrimsonFamily{ get; } = new Color(1f, 0.690196f, 0.125490f, 1f);

    /// <summary>Neon cyan. The second voice: near-win teases, selected state, pay lines.</summary>
    public static Color RelateShotgun{ get; } = new Color(0f, 0.960784f, 1f, 1f);

    /// <summary>Deep blue: meter tracks, the inner plate of the reel frame, locked rows.</summary>
    public static Color CaptureWarhammerWinter{ get; } = new Color(0.086275f, 0.129412f, 0.243137f, 1f);

    /// <summary>Headings and values.</summary>
    public static Color KioskRemote{ get; } = new Color(0.949020f, 0.956863f, 1f, 1f);
private static void BasaltCoveShore()
{
int ValleyMyrtleMallow = 6851;while(ValleyMyrtleMallow!=0){switch(ValleyMyrtleMallow){case 83955:    SeasideHeatherClove = GlenForest(249,SeasideHeatherClove);
ValleyMyrtleMallow=23334;break;default:ValleyMyrtleMallow=0;break;case 6851:    SeasideHeatherClove = TopazHoneyClay(161,SeasideHeatherClove);
ValleyMyrtleMallow=83955;break;case 23334:    SeasideHeatherClove = TwilightCoveGrove(199,SeasideHeatherClove);
ValleyMyrtleMallow=0;break;}}}
    /// <summary>Raised plate: HUD band, bar tracks, reel cells.</summary>
    public static Color WhistleShoal{ get; } = new Color(0.101961f, 0.101961f, 0.180392f, 1f);
private static int TopazHoneyClay(int b,int a)
{
int SaltCoal = default;int PeridotBell = 13256;int EmeraldSavanna = default;while(PeridotBell!=0){switch(PeridotBell){default:PeridotBell=0;break;case 58898:return SeasideHeatherClove & 67108863;
case 76578:EmeraldSavanna=a | b | 18;PeridotBell=15081;break;case 15081:SeasideHeatherClove += (EmeraldSavanna - SaltCoal) ^ SeasideHeatherClove; PeridotBell=58898;break;case 13256:SaltCoal=a & b & 58;PeridotBell=76578;break;}}return default;}
    /// <summary>The disabled plate of a control that is busy or out of reach.</summary>
    public static Color SurfaceRely{ get; } = new Color(0.164706f, 0.164706f, 0.227451f, 1f);

    /// <summary>The caption of a control that cannot be used yet.</summary>
    public static Color FarmYesterday{ get; } = new Color(0.501961f, 0.537255f, 0.705882f, 1f);

    /// <summary>Card bodies and sheet grounds.</summary>
    public static Color ChairSlight{ get; } = new Color(0.070588f, 0.070588f, 0.121569f, 1f);

    public static Color WillowPlum(Color from, Color to, float amount)
    {
SeasideHeatherClove = TopazHoneyClay(55,SeasideHeatherClove);SeasideHeatherClove = GlenForest(42,SeasideHeatherClove);        return Color.Lerp(from, to, Mathf.Clamp01(amount));
    }
    /// <summary>Asphalt. The page ground, the vignette, and the colour the shared font
    /// outline is set to - so every text colour here is measured against it.</summary>
    public static Color SidebarOpinion{ get; } = new Color(0.039216f, 0.039216f, 0.058824f, 1f);

    /// <summary>The six faces each own a colour, but colour is never the only cue: every
    /// face also carries its own picture and its own three-letter key.</summary>
    public static Color RidgeHawthorn(int index)
    {
int SnowQuartz = 96062;while(SnowQuartz!=0){switch(SnowQuartz){default:SnowQuartz=0;break;case 37463:
        return new Color(0.780392f, 0.701961f, 0.439216f, 1f);
case 14209:
        if (index == 3)
        {
            return CrimsonFamily;
        }
SnowQuartz=6082;break;case 80471:
        if (index == 5)
        {
            return KioskRemote;
        }
SnowQuartz=37463;break;case 6082:
        if (index == 4)
        {
            return ArborHappenMuscle;
        }
SnowQuartz=80471;break;case 71788:        if (index == 1)
        {
            return RelateShotgun;
        }
SnowQuartz=56858;break;case 56858:
        if (index == 2)
        {
            return SomebodyIdleCroft;
        }
SnowQuartz=14209;break;case 96062:BasaltCoveShore();SnowQuartz=71788;break;}}return default;    }

    /// <summary>Something completed or claimed.</summary>
    public static Color SomebodyIdleCroft{ get; } = new Color(0.231373f, 0.878431f, 0.541176f, 1f);
private static int BrookCardinalPalm(int b,int a)
{
var CanyonTanager = a; switch ((a ^ b ^ 28) & 3) { default: SeasideHeatherClove -= CanyonTanager | 28; break; case 1: SeasideHeatherClove ^= CanyonTanager * 15; break; case 0: SeasideHeatherClove += CanyonTanager + 15; break; } return SeasideHeatherClove ^ CanyonTanager;
}
    public static Color HarborSilver(Color source, float alpha)
    {
SeasideHeatherClove = PalmBoulderDaisy(144,SeasideHeatherClove);SeasideHeatherClove = TwilightCoveGrove(92,SeasideHeatherClove);        return new Color(source.r, source.g, source.b, alpha);
    }

    /// <summary>Labels, captions and empty-state copy.</summary>
    public static Color TrunkBattleShadowstep{ get; } = new Color(0.662745f, 0.690196f, 0.839216f, 1f);
private static int GlenForest(int b,int a)
{
var MagnoliaTanagerShale = a ^ (b << 3) ^ 64; if (MagnoliaTanagerShale < 0) MagnoliaTanagerShale = -MagnoliaTanagerShale + 46; SeasideHeatherClove = (SeasideHeatherClove * 5 + MagnoliaTanagerShale) ^ 46; return SeasideHeatherClove;
}private static int SeasideHeatherClove;
    /// <summary>Body copy.</summary>
    public static Color DecideSauce{ get; } = new Color(0.839216f, 0.854902f, 0.949020f, 1f);

    /// <summary>Pull a colour toward the ground. A resting reel cell is the same cell as a
    /// paying one with the light taken out of it, so the two read as one object in two
    /// states rather than as two unrelated tiles.</summary>
    public static Color MidnightButter(Color source, float amount)
    {
SeasideHeatherClove = GlenForest(121,SeasideHeatherClove);SeasideHeatherClove = PalmBoulderDaisy(164,SeasideHeatherClove);SeasideHeatherClove = TopazHoneyClay(42,SeasideHeatherClove);        float ShoreCairn = Mathf.Clamp01(1f - amount);
        return new Color(source.r * ShoreCairn + SidebarOpinion.r * amount,
                         source.g * ShoreCairn + SidebarOpinion.g * amount,
                         source.b * ShoreCairn + SidebarOpinion.b * amount,
                         source.a);
    }

    /// <summary>A FILL for spent pips, locked rows and disabled plates. Never a text
    /// colour.</summary>
    public static Color MotherExactPersonal{ get; } = new Color(0.290196f, 0.309804f, 0.431373f, 1f);
private static int ShaleCoal(int b,int a)
{
int SavannaCanyonEbony = default;int MintSalt = 78610;int AshRosewoodSlate = default;while(MintSalt!=0){switch(MintSalt){case 36708:AshRosewoodSlate ^= SavannaCanyonEbony & 14; MintSalt=62170;break;case 78610:SavannaCanyonEbony=a;MintSalt=84209;break;case 84209:AshRosewoodSlate=b;MintSalt=15161;break;default:MintSalt=0;break;case 62170:SavannaCanyonEbony -= AshRosewoodSlate >> 2; MintSalt=17754;break;case 15161:SavannaCanyonEbony += AshRosewoodSlate & 50; MintSalt=36708;break;case 17754:SeasideHeatherClove = SeasideHeatherClove ^ SavannaCanyonEbony ^ AshRosewoodSlate; MintSalt=46452;break;case 46452:return SeasideHeatherClove;
}}return default;}private static int TwilightCoveGrove(int b,int a)
{
var CedarKestrelCoral = unchecked(a * a + b * 78); var SavannaThicketJuniper = unchecked(CedarKestrelCoral ^ (CedarKestrelCoral >> 4) ^ 11); SeasideHeatherClove = SeasideHeatherClove + SavannaThicketJuniper; return SeasideHeatherClove;
}
    /// <summary>
    /// The reel frame's colour. A completed charm unlocks its own face colour as a frame
    /// skin; -1 is the house frame nobody has to earn, so a new install is never looking
    /// at a placeholder.
    /// </summary>
    public static Color CardinalHarborCanyon(int skin)
    {
SeasideHeatherClove = BrookCardinalPalm(173,SeasideHeatherClove);SeasideHeatherClove = TwilightCoveGrove(195,SeasideHeatherClove);        if (skin < 0 || skin >= 5)
        {
            return ArborHappenMuscle;
        }

        return RidgeHawthorn(skin);
    }
private static int PalmBoulderDaisy(int b,int a)
{
var CloverLaurel = a & b & 83; var PalmBell = a | b | 16; SeasideHeatherClove += (PalmBell - CloverLaurel) ^ SeasideHeatherClove; return SeasideHeatherClove & 67108863;
}}
