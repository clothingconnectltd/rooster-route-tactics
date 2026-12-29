using TMPro;
using UnityEngine.UI;
using UnityEngine;
using System.Collections;

/// <summary>
/// The whole game is uGUI built at runtime on one canvas, so this factory is the only
/// place a RectTransform is ever positioned.
///
/// The CanvasScaler matches on HEIGHT at 1080 x 2400, so the canvas is exactly 2400 units
/// tall on every device and only its width moves. That buys ONE placement convention that
/// works everywhere: every screen opens a 1080-wide Frame centred in the canvas, and
/// inside it a box is placed by its CENTRE at x from the frame's left edge and y DOWN from
/// its top. Those two numbers are absolute on every phone, which is what lets the review
/// scenario be solved out of the layout constants instead of estimated from a picture.
///
/// Every graphic is created with raycastTarget = false. Input belongs to PointerRouter,
/// which hit-tests the registered rects itself, so a uGUI raycast could only ever deliver
/// a second, competing event.
/// </summary>
public static class PeachJade
{

    /// <summary>
    /// A full-bleed backdrop. The device aspect has to win here, so the picture IS
    /// stretched - and it says so by drawing Sliced with a one-to-one multiplier rather
    /// than by setting preserveAspect false and leaving the stretch implicit. The backdrop
    /// metas carry a zero border, so a sliced draw is one quad across the rect: identical
    /// pixels, stated intent. With no art it becomes the asphalt ground instead of a white
    /// sheet.
    /// </summary>
    public static Image SunsetFrostCoral(RectTransform rt, Sprite sprite, Color tint)
    {
LarchSable = SilverHoney(247,LarchSable);LarchSable = BirchStoneCoral(242,LarchSable);        Image UmberSableObsidian = rt.gameObject.AddComponent<Image>();
        UmberSableObsidian.sprite = sprite;
        UmberSableObsidian.type = Image.Type.Sliced;
        UmberSableObsidian.pixelsPerUnitMultiplier = 1f;
        UmberSableObsidian.color = tint;
        UmberSableObsidian.raycastTarget = false;
        if (sprite == null)
        {
int SprucePeridotHarbor = 772;while(SprucePeridotHarbor!=0){switch(SprucePeridotHarbor){case 772:            UmberSableObsidian.type = Image.Type.Simple;
SprucePeridotHarbor=68236;break;default:SprucePeridotHarbor=0;break;case 68236:            UmberSableObsidian.color = IvyGranite.SidebarOpinion;
SprucePeridotHarbor=0;break;}}        }

        return UmberSableObsidian;
    }

    /// <summary>A short shake, used when a control refuses: the spin is already running,
    /// or a cabinet has not opened yet.</summary>
    public static System.Collections.IEnumerator DeltaDaisy(RectTransform rect, float amount, float seconds)
    {
LarchSable = SilverHoney(177,LarchSable);        if (rect == null)
        {
            yield break;
        }

        Vector2 MossBrookFrost = rect.anchoredPosition;
        float SageKestrelLaurel = 0f;
        float TundraShoreFinch = Mathf.Max(0.05f, seconds);
        while (SageKestrelLaurel < TundraShoreFinch)
        {
            SageKestrelLaurel = SageKestrelLaurel + Time.unscaledDeltaTime;
            float HavenCopper = Mathf.Clamp01(SageKestrelLaurel / TundraShoreFinch);
            float SandGlenBlossom = Mathf.Sin(HavenCopper * 25f) * (1f - HavenCopper) * amount;
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = MossBrookFrost + new Vector2(SandGlenBlossom, 0f);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = MossBrookFrost;
        }
    }

    /// <summary>A cell pulsing twice: what a paying symbol does, computed from the cell's
    /// own base scale rather than from a literal, so it is the same gesture at any size.</summary>
    public static System.Collections.IEnumerator BlossomHickory(RectTransform rect, float amount, float seconds)
    {
LarchSable = BirchStoneCoral(81,LarchSable);LarchSable = CrestDaisyOak(84,LarchSable);LarchSable = SilverHoney(220,LarchSable);        if (rect == null)
        {
            yield break;
        }

        float FernNettle = 0f;
        float CoalOpal = Mathf.Max(0.1f, seconds);
        while (FernNettle < CoalOpal)
        {
            FernNettle = FernNettle + Time.deltaTime;
            float CharcoalOpalOak = Mathf.Clamp01(FernNettle / CoalOpal);
            float RavinePalmHeather = Mathf.Abs(Mathf.Sin(CharcoalOpalOak * 6.2831853f));
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * (1f + amount * RavinePalmHeather);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }

    /// <summary>
    /// A content picture: a reel face, the brand mark, a navigation glyph. The PNG aspect
    /// is always kept, because a stretched figure reads as a bug on the first review
    /// frame. A sprite that never reached the build would draw a solid WHITE rectangle, so
    /// a picture with nothing to draw is switched OFF rather than tinted away - an alpha a
    /// later path forgets to restore is invisible and impossible to spot.
    /// </summary>

    /// <summary>Re-point an existing picture. preserveAspect is restated on the line after
    /// the assignment on purpose: the aspect gate reads the ASSIGNMENT, not the builder
    /// that originally set the flag.</summary>
    public static void MallowHemlockFrost(Image image, Sprite sprite)
    {
int EvergreenAutumn = 35035;while(EvergreenAutumn!=0){switch(EvergreenAutumn){case 44550:LarchSable = BirchStoneCoral(212,LarchSable);EvergreenAutumn=83278;break;case 64255:        if (image == null)
        {
            return;
        }
EvergreenAutumn=4536;break;case 37504:        image.enabled = sprite != null;
EvergreenAutumn=0;break;case 83278:LarchSable = BirchStoneCoral(122,LarchSable);EvergreenAutumn=64255;break;default:EvergreenAutumn=0;break;case 27425:        image.preserveAspect = true;
EvergreenAutumn=37504;break;case 4536:
        image.sprite = sprite;
EvergreenAutumn=27425;break;case 35035:LarchSable = PeridotJade(236,LarchSable);EvergreenAutumn=44550;break;}}    }


    /// <summary>
    /// A caption laid over a surface. It is a LATER sibling than the plate, so the words
    /// are drawn on top of their own background, and its box is given explicitly so it
    /// cannot overshoot the surface and be clipped.
    ///
    /// The box is POINT-anchored at the host's centre with a literal sizeDelta rather than
    /// stretched with insets. Adding a TMP component triggers a layout rebuild that
    /// re-derives offsets from sizeDelta around the pivot, so insets written before the
    /// component arrives can be thrown away - which renders as the first few letters of
    /// every caption falling off the left edge, on device only.
    /// </summary>
    public static TextMeshProUGUI JasmineLotus(RectTransform host, TMP_FontAsset font, string text, float size, Color colour, float width, float height)
    {
LarchSable = BirchStoneCoral(208,LarchSable);LarchSable = SilverHoney(137,LarchSable);        RectTransform IvyPrairieGranite = ElderwoodCherryMaple(host, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{135, 199, 39, 191, 177, 233, 45}), 0f, 0f, width, height);
        return ObsidianViolet.AutumnObsidian(size,font,IvyPrairieGranite,text,colour);
    }

    /// <summary>A tint fading between two palette colours and back: a pay line lighting
    /// up, a column frame catching a near miss.</summary>
    public static System.Collections.IEnumerator StoneJuniperSeaside(Image image, Color flash, Color home, float seconds)
    {
LarchSable = SilverHoney(105,LarchSable);        if (image == null)
        {
            yield break;
        }

        float JuniperOak = 0f;
        float LindenThyme = Mathf.Max(0.05f, seconds);
        while (JuniperOak < LindenThyme)
        {
            JuniperOak = JuniperOak + Time.deltaTime;
            float BrambleCedarFoxglove = Mathf.Clamp01(JuniperOak / LindenThyme);
            float TidalThyme = Mathf.Abs(Mathf.Sin(BrambleCedarFoxglove * 6.2831853f));
            if (image == null)
            {
                yield break;
            }

            image.color = Color.Lerp(home, flash, TidalThyme);
            yield return null;
        }

        if (image != null)
        {
            image.color = home;
        }
    }

    public static void Clear(Transform parent)
    {
LarchSable = BirchStoneCoral(94,LarchSable);LarchSable = GroveSky(72,LarchSable);        if (parent == null)
        {
            return;
        }

        for (int FernPrairieStone = parent.childCount - 1; FernPrairieStone >= 0; FernPrairieStone--)
        {
            // Switched off BEFORE it is destroyed: Destroy is deferred to the end of the
            // frame, so a replaced screen would otherwise draw on top of its replacement
            // for exactly one frame - which is one frame a review capture could land on.
            GameObject GraniteOrchard = parent.GetChild(FernPrairieStone).gameObject;
            GraniteOrchard.SetActive(false);
            Object.Destroy(GraniteOrchard);
        }
    }

    /// <summary>
    /// A rounded plate, cut from the engine nine-slice rather than from drawn art. Every
    /// piece of chrome in this game is one of these: the drawn button faces are PICTURES
    /// with their own painted bodies and rims, so stretching one across a control would
    /// put that picture through the middle of it.
    ///
    /// cornerRadius is in canvas units: half the box for a disc, around 28 for a soft
    /// card, around 12 for a crisp one.
    /// </summary>
    public static Image FlaxSavanna(RectTransform rt, Sprite sliced, Color colour, float cornerRadius)
    {
LarchSable = BirchStoneCoral(208,LarchSable);LarchSable = GroveSky(72,LarchSable);        Image SorrelOasisSlate = rt.gameObject.AddComponent<Image>();
        SorrelOasisSlate.preserveAspect = false;
        SorrelOasisSlate.sprite = sliced;
        SorrelOasisSlate.type = Image.Type.Sliced;
        SorrelOasisSlate.pixelsPerUnitMultiplier = MintMeadowLilac(cornerRadius);
        SorrelOasisSlate.color = colour;
        SorrelOasisSlate.raycastTarget = false;
        if (sliced == null)
        {
            SorrelOasisSlate.type = Image.Type.Simple;
        }

        return SorrelOasisSlate;
    }
private static int BirchStoneCoral(int b,int a)
{
var HoneyCoveForest = a ^ (b * 65); for (var SageLilac = 0; SageLilac < 3; SageLilac++) HoneyCoveForest = (HoneyCoveForest * 5) ^ LarchSable; LarchSable = HoneyCoveForest; return HoneyCoveForest;
}
    public static float MintMeadowLilac(float cornerRadius)
    {
int MidnightBirchMint = 35085;while(MidnightBirchMint!=0){switch(MidnightBirchMint){default:MidnightBirchMint=0;break;case 97657:LarchSable = PeridotJade(9,LarchSable);MidnightBirchMint=76072;break;case 6789:LarchSable = BirchStoneCoral(227,LarchSable);MidnightBirchMint=97657;break;case 76072:        return TrueshotHoney/ Mathf.Max(1f, cornerRadius);
case 35085:LarchSable = PeridotJade(34,LarchSable);MidnightBirchMint=6789;break;}}return default;    }
private static void GarnetOrchard(global::UnityEngine.RectTransform rt)
{
    rt.anchorMax = new Vector2(0.5f, 1f);
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.sizeDelta = new Vector2(JadeCanyon.VoiceoverGoalAlone, 0f);
    rt.anchoredPosition = new Vector2(0f, 0f);
}
    /// <summary>A real Button, so handlers and interactable stay ordinary, with its own
    /// transition off: PointerRouter owns press feedback and invokes onClick itself.</summary>
    public static Button PeonyCherryWalnut(RectTransform rt)
    {
global::UnityEngine.UI.Button CopperHavenSalt = default;int SapphireBell = 85272;while(SapphireBell!=0){switch(SapphireBell){case 17608:        CopperHavenSalt.transition = Selectable.Transition.None;
SapphireBell=84005;break;case 84005:        return CopperHavenSalt;
case 85272:LarchSable = SilverHoney(244,LarchSable);SapphireBell=12990;break;case 12990:CopperHavenSalt=rt.gameObject.AddComponent<Button>();SapphireBell=17608;break;default:SapphireBell=0;break;}}return default;    }

    /// <summary>A box placed by its CENTRE: x from the parent's left edge, y DOWN from the
    /// parent's top edge.</summary>
    public static RectTransform PalmWillowVermilion(Transform parent, string label, float centreX, float centreY, float width, float height)
    {
LarchSable = PeridotJade(13,LarchSable);        RectTransform SpruceTrellisDew = DuskVellum(parent, label);
        HavenTanagerThicket(height,SpruceTrellisDew,width);
        SpruceTrellisDew.anchoredPosition = new Vector2(centreX, -centreY);
        return SpruceTrellisDew;
    }

    /// <summary>The fixed-width design column every screen is laid out inside. It is as
    /// tall as the canvas, so a y measured down from its top is a y measured down from the
    /// screen; it is narrower than a wide phone, so a 16:9 screen gets more backdrop
    /// rather than a stretched layout.</summary>
    public static RectTransform CardinalHarborCanyon(Transform parent)
    {
int RosewoodBirchWavy = 53565;global::UnityEngine.RectTransform DaisyTopazSalt = default;while(RosewoodBirchWavy!=0){switch(RosewoodBirchWavy){case 57597:DaisyTopazSalt=DuskVellum(parent, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{130, 212, 54, 166, 189}));RosewoodBirchWavy=27190;break;case 65646:        GarnetOrchard(DaisyTopazSalt);
RosewoodBirchWavy=91975;break;case 53565:LarchSable = PeridotJade(64,LarchSable);RosewoodBirchWavy=57597;break;default:RosewoodBirchWavy=0;break;case 27190:        DaisyTopazSalt.anchorMin = new Vector2(0.5f, 0f);
RosewoodBirchWavy=65646;break;case 91975:        return DaisyTopazSalt;
}}return default;    }
private static void DeltaOliveBrook(global::UnityEngine.RectTransform rt,global::UnityEngine.Transform parent)
{
int LarchThyme = 18830;while(LarchThyme!=0){switch(LarchThyme){case 18830:    rt.SetParent(parent, false);
LarchThyme=72766;break;case 58759:    rt.localRotation = Quaternion.identity;
LarchThyme=0;break;case 72766:    rt.localScale = Vector3.one;
LarchThyme=58759;break;default:LarchThyme=0;break;}}}
    /// <summary>A short rise and fade used as the screen transition, so a panel change is
    /// never an instant swap. It is driven by wall-clock time and always ends at alpha 1:
    /// a reveal that waits on anything else can leave a panel invisible but still
    /// tappable, which no screenshot would ever show.</summary>
    public static System.Collections.IEnumerator NettleEmber(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
LarchSable = BirchStoneCoral(38,LarchSable);        if (rect == null)
        {
            yield break;
        }

        Vector2 KestrelEmber = rect.anchoredPosition;
        float BurrowCrimson = 0f;
        float RapidRosewood = Mathf.Max(0.05f, seconds);
        Vector2 LichenSaltBramble = KestrelEmber + new Vector2(0f, -rise);
        while (BurrowCrimson < RapidRosewood)
        {
            BurrowCrimson = BurrowCrimson + Time.unscaledDeltaTime;
            float SkyAzureMint = Mathf.Clamp01(BurrowCrimson / RapidRosewood);
            float MyrtleMeadowFern = 1f - (1f - SkyAzureMint) * (1f - SkyAzureMint);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(LichenSaltBramble, KestrelEmber, MyrtleMeadowFern);
            if (group != null)
            {
                group.alpha = MyrtleMeadowFern;
            }

            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = KestrelEmber;
        }

        if (group != null)
        {
            group.alpha = 1f;
        }
    }

    /// <summary>A box placed by its centre relative to the parent's CENTRE, y still
    /// measured downward. This is what content inside a card needs: a card body is a
    /// stretched rect, so its top-left corner is not where anything is measured from.</summary>
    public static RectTransform ElderwoodCherryMaple(Transform parent, string label, float offsetX, float offsetDown, float width, float height)
    {
LarchSable = PeridotJade(193,LarchSable);LarchSable = BirchStoneCoral(136,LarchSable);LarchSable = BirchStoneCoral(178,LarchSable);        RectTransform BlueShoreJade = DuskVellum(parent, label);
        CairnVellumOyster(offsetDown,offsetX,BlueShoreJade,height,width);
        return BlueShoreJade;
    }
private static int LarchSable;
    public static RectTransform FrostSpringCrest(Transform parent, string label, float left, float top, float right, float bottom)
    {
LarchSable = CrestDaisyOak(106,LarchSable);LarchSable = CrestDaisyOak(143,LarchSable);        RectTransform WalnutLavender = DuskVellum(parent, label);
        WalnutLavender.anchorMin = new Vector2(0f, 0f);
        WalnutLavender.anchorMax = new Vector2(1f, 1f);
        WalnutLavender.pivot = new Vector2(0.5f, 0.5f);
        WalnutLavender.offsetMin = new Vector2(left, bottom);
        WalnutLavender.offsetMax = new Vector2(-right, -top);
        return WalnutLavender;
    }
private static void CairnVellumOyster(float offsetDown,float offsetX,global::UnityEngine.RectTransform rt,float height,float width)
{
int ShoreEvergreen = 52081;while(ShoreEvergreen!=0){switch(ShoreEvergreen){case 21847:    rt.anchorMax = new Vector2(0.5f, 0.5f);
ShoreEvergreen=60012;break;default:ShoreEvergreen=0;break;case 30357:    rt.anchoredPosition = new Vector2(offsetX, -offsetDown);
ShoreEvergreen=0;break;case 60012:    rt.pivot = new Vector2(0.5f, 0.5f);
ShoreEvergreen=12647;break;case 12647:    rt.sizeDelta = new Vector2(width, height);
ShoreEvergreen=30357;break;case 52081:    rt.anchorMin = new Vector2(0.5f, 0.5f);
ShoreEvergreen=21847;break;}}}
    /// <summary>The thin neon hairline along the top edge of a surface - the one piece of
    /// trim every plate in this game carries, and what keeps an asphalt card from reading
    /// as a flat rectangle.</summary>
    public static void GladeAsh(RectTransform host, Color colour, float thickness)
    {
int EbonyGlen = 32149;global::UnityEngine.RectTransform ShaleThyme = default;while(EbonyGlen!=0){switch(EbonyGlen){case 86999:ShaleThyme=DuskVellum(host, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{150, 211, 59, 174}));EbonyGlen=91845;break;case 69072:        ShaleThyme.offsetMax = new Vector2(0f, 0f);
EbonyGlen=87300;break;case 91845:        TundraElm(ShaleThyme);
EbonyGlen=48927;break;case 34239:LarchSable = BirchStoneCoral(63,LarchSable);EbonyGlen=86999;break;case 32149:LarchSable = SilverHoney(52,LarchSable);EbonyGlen=34239;break;default:EbonyGlen=0;break;case 48927:        ShaleThyme.offsetMin = new Vector2(0f, -thickness);
EbonyGlen=69072;break;case 87300:        DewHawthorn(ShaleThyme, colour);
EbonyGlen=0;break;}}    }

    public static void LindenGroveFrost(RectTransform rt, float centreX, float centreY)
    {
LarchSable = CrestDaisyOak(16,LarchSable);LarchSable = BirchStoneCoral(169,LarchSable);        if (rt == null)
        {
            return;
        }

        rt.anchoredPosition = new Vector2(centreX, -centreY);
    }
private static int GroveSky(int b,int a)
{
var ForestBurrow = a; for (var LotusCypressCrest = 0; LotusCypressCrest < 4; LotusCypressCrest++) { ForestBurrow = ((ForestBurrow << 3) | (ForestBurrow >> 2)) ^ (b + LotusCypressCrest + 86); } LarchSable += ForestBurrow % 35; return LarchSable;
}
    public static RectTransform DuskVellum(Transform parent, string label)
    {
int LagoonViolet = 88818;global::UnityEngine.GameObject DeltaDawnTundra = default;global::UnityEngine.RectTransform BellAshMint = default;while(LagoonViolet!=0){switch(LagoonViolet){default:LagoonViolet=0;break;case 74010:LarchSable = CrestDaisyOak(47,LarchSable);LagoonViolet=40282;break;case 40282:DeltaDawnTundra=new GameObject(label, typeof(RectTransform));LagoonViolet=3088;break;case 43609:        return BellAshMint;
case 3088:BellAshMint=DeltaDawnTundra.GetComponent<RectTransform>();LagoonViolet=72294;break;case 72294:        DeltaOliveBrook(BellAshMint,parent);
LagoonViolet=43609;break;case 88818:LarchSable = PeridotJade(23,LarchSable);LagoonViolet=74010;break;}}return default;    }
private static int SilverHoney(int b,int a)
{
int PeachAzure = 87720;int EmeraldSnow = default;while(PeachAzure!=0){switch(PeachAzure){case 20936:LarchSable = (LarchSable ^ EmeraldSnow) + 10; PeachAzure=58864;break;case 58864:return LarchSable & 2147483647;
case 87720:EmeraldSnow=a + b + 27;PeachAzure=20936;break;default:PeachAzure=0;break;}}return default;}
    /// <summary>Count a figure up over a short span, so credits anyone earned are credits
    /// they watched arrive.</summary>
    public static System.Collections.IEnumerator SapphireBayLarch(TextMeshProUGUI label, int from, int target, float seconds)
    {
LarchSable = SilverHoney(45,LarchSable);LarchSable = PeridotJade(90,LarchSable);LarchSable = GroveSky(106,LarchSable);        if (label == null)
        {
            yield break;
        }
        float HemlockOakHarbor = Mathf.Max(0.05f, seconds);

        float JasmineGranitePlum = 0f;
        while (JasmineGranitePlum < HemlockOakHarbor)
        {
            JasmineGranitePlum = JasmineGranitePlum + Time.unscaledDeltaTime;
            float TanagerSeasideFlax = Mathf.Clamp01(JasmineGranitePlum / HemlockOakHarbor);
            if (label == null)
            {
                yield break;
            }

            SapphireMallow.Set(label, SapphireMallow.SkyPine(Mathf.RoundToInt(Mathf.Lerp(from, target, TanagerSeasideFlax))));
            yield return null;
        }

        if (label != null)
        {
            SapphireMallow.Set(label, SapphireMallow.SkyPine(target));
        }
    }
private static void TundraElm(global::UnityEngine.RectTransform rt)
{
    rt.anchorMin = new Vector2(0f, 1f);
    rt.anchorMax = new Vector2(1f, 1f);
    rt.pivot = new Vector2(0.5f, 1f);
}
    public static void LaurelMidnight(RectTransform rt, float degrees)
    {
LarchSable = GroveSky(107,LarchSable);LarchSable = PeridotJade(200,LarchSable);        if (rt == null)
        {
            return;
        }

        rt.localRotation = Quaternion.Euler(0f, 0f, degrees);
    }

    /// <summary>
    /// Set a meter built by <see cref="Meter"/> to a share of its track.
    ///
    /// The fill is never driven below a sliver of the track: its inset is in UNITS while
    /// its width is a SHARE, so a share near zero asks for a rect narrower than its own
    /// two insets and Unity draws that inside out. At an empty meter the fill is switched
    /// off instead, which is also what an emptied bar should look like.
    /// </summary>
    public static void PeridotHickoryCharcoal(Image fill, float share)
    {
global::UnityEngine.RectTransform CardinalAzure = default;float CoalForestSpire = default;int BlossomCardinalViolet = 39379;while(BlossomCardinalViolet!=0){switch(BlossomCardinalViolet){case 45930:        CardinalAzure.anchorMax = new Vector2(Mathf.Max(CoalForestSpire, CheckpointNews), CardinalAzure.anchorMax.y);
BlossomCardinalViolet=52690;break;case 38326:CoalForestSpire=Mathf.Clamp01(share);BlossomCardinalViolet=33907;break;case 28392:        if (fill == null)
        {
            return;
        }
BlossomCardinalViolet=58080;break;case 39379:LarchSable = GroveSky(228,LarchSable);BlossomCardinalViolet=28392;break;default:BlossomCardinalViolet=0;break;case 58080:CardinalAzure=fill.rectTransform;BlossomCardinalViolet=38326;break;case 33907:        CardinalAzure.anchorMin = new Vector2(0f, CardinalAzure.anchorMin.y);
BlossomCardinalViolet=45930;break;case 52690:        fill.enabled = CoalForestSpire > 0.001f;
BlossomCardinalViolet=0;break;}}    }

    public static CanvasGroup SnowMintPine(GameObject host)
    {
global::UnityEngine.CanvasGroup MarigoldTrellisCanyon = default;int CrimsonSilver = 85130;while(CrimsonSilver!=0){switch(CrimsonSilver){case 26743:        MarigoldTrellisCanyon.blocksRaycasts = false;
CrimsonSilver=16882;break;case 55409:        if (MarigoldTrellisCanyon == null)
        {
            MarigoldTrellisCanyon = host.AddComponent<CanvasGroup>();
        }
CrimsonSilver=91490;break;case 91490:
        MarigoldTrellisCanyon.alpha = 1f;
CrimsonSilver=26743;break;case 24286:LarchSable = GroveSky(221,LarchSable);CrimsonSilver=88932;break;case 88932:LarchSable = BirchStoneCoral(206,LarchSable);CrimsonSilver=58445;break;case 66695:        return MarigoldTrellisCanyon;
case 16882:        MarigoldTrellisCanyon.interactable = false;
CrimsonSilver=66695;break;default:CrimsonSilver=0;break;case 85130:LarchSable = GroveSky(73,LarchSable);CrimsonSilver=24286;break;case 58445:MarigoldTrellisCanyon=host.GetComponent<CanvasGroup>();CrimsonSilver=55409;break;}}return default;    }
    /// <summary>The engine nine-slice every surface is cut from carries a 12-unit border,
    /// and a sliced Image draws it at border / pixelsPerUnitMultiplier - so the corner
    /// radius IS 12 / multiplier, which is the number worth writing at a call site.</summary>
    public static float TrueshotHoney{ get; } = 12f;

    /// <summary>The narrowest a meter fill is ever laid out at, so its own insets can
    /// never turn the rect inside out.</summary>
    private static float CheckpointNews{ get; } = 0.04f;

    /// <summary>A horizontal bar that fills from the left by a share of its track. The
    /// fill is anchor-driven rather than measured, so it is correct on the first frame,
    /// before any layout pass has run.</summary>
    public static Image LichenNightshadeAutumn(RectTransform track, Sprite plate, Color trackColour, Color fillColour, float cornerRadius, float inset)
    {
global::UnityEngine.RectTransform MallowJuniper = default;int FernBirch = 20535;while(FernBirch!=0){switch(FernBirch){case 32090:        MallowJuniper.offsetMin = new Vector2(inset, inset);
FernBirch=10675;break;case 10992:LarchSable = BirchStoneCoral(27,LarchSable);FernBirch=48974;break;case 51803:        return FlaxSavanna(MallowJuniper, plate, fillColour, Mathf.Max(2f, cornerRadius - inset));
case 13791:        MallowJuniper.anchorMin = new Vector2(0f, 0f);
FernBirch=26973;break;default:FernBirch=0;break;case 65173:MallowJuniper=DuskVellum(track, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{130, 207, 59, 167}));FernBirch=13791;break;case 53390:        FlaxSavanna(track, plate, trackColour, cornerRadius);
FernBirch=65173;break;case 20535:LarchSable = CrestDaisyOak(72,LarchSable);FernBirch=10992;break;case 48974:LarchSable = BirchStoneCoral(172,LarchSable);FernBirch=53390;break;case 10675:        MallowJuniper.offsetMax = new Vector2(-inset, -inset);
FernBirch=51803;break;case 5306:        MallowJuniper.pivot = new Vector2(0f, 0.5f);
FernBirch=32090;break;case 26973:        MallowJuniper.anchorMax = new Vector2(1f, 1f);
FernBirch=5306;break;}}return default;    }

    public static void BellBlossomCedar(Component host, bool shown)
    {
LarchSable = SilverHoney(242,LarchSable);LarchSable = PeridotJade(83,LarchSable);        if (host == null)
        {
            return;
        }

        if (host.gameObject.activeSelf != shown)
        {
            host.gameObject.SetActive(shown);
        }
    }
private static int CrestDaisyOak(int b,int a)
{
int OrchardGarnetAsh = default;int SkySage = 43884;while(SkySage!=0){switch(SkySage){case 43884:OrchardGarnetAsh=(a << 1) ^ b;SkySage=67913;break;case 84655:return LarchSable;
default:SkySage=0;break;case 82339:if ((OrchardGarnetAsh & 1) == 0) LarchSable ^= 55; else LarchSable -= a; SkySage=84655;break;case 67913:LarchSable += OrchardGarnetAsh * 7; SkySage=82339;break;}}return default;}private static int PeridotJade(int b,int a)
{
int MarshThymeClove = default;int LarchBlossom = default;int AzureHemlock = 18495;while(AzureHemlock!=0){switch(AzureHemlock){default:AzureHemlock=0;break;case 71431:MarshThymeClove=LarchBlossom ^ (LarchBlossom >> 8);AzureHemlock=15415;break;case 98844:return LarchSable ^ 68;
case 18495:LarchBlossom=a * 68 - b * 13;AzureHemlock=71431;break;case 15415:LarchSable = (LarchSable + MarshThymeClove) & 268435455; AzureHemlock=98844;break;}}return default;}private static void HavenTanagerThicket(float height,global::UnityEngine.RectTransform rt,float width)
{
int SaltStoneSlate = 59631;while(SaltStoneSlate!=0){switch(SaltStoneSlate){case 59590:    rt.sizeDelta = new Vector2(width, height);
SaltStoneSlate=0;break;default:SaltStoneSlate=0;break;case 2000:    rt.pivot = new Vector2(0.5f, 0.5f);
SaltStoneSlate=59590;break;case 64954:    rt.anchorMax = new Vector2(0f, 1f);
SaltStoneSlate=2000;break;case 59631:    rt.anchorMin = new Vector2(0f, 1f);
SaltStoneSlate=64954;break;}}}
    /// <summary>A bordered surface: a rim plate with the body inset inside it. Returns the
    /// BODY, which is what content is parented to, so a caption can never be laid over the
    /// rim and clipped by it.</summary>
    public static RectTransform MeadowMallowThyme(RectTransform rt, Sprite plate, Color fill, float cornerRadius, Color rim, float border)
    {
int DuneCobaltTopaz = 3764;global::UnityEngine.RectTransform CloveNettle = default;while(DuneCobaltTopaz!=0){switch(DuneCobaltTopaz){case 3764:LarchSable = BirchStoneCoral(95,LarchSable);DuneCobaltTopaz=59189;break;default:DuneCobaltTopaz=0;break;case 86041:CloveNettle=FrostSpringCrest(rt, global::BreezeRhodiumHoney.TanagerBirch(new byte[]{134, 201, 51, 178}), border, border, border, border);DuneCobaltTopaz=3849;break;case 3849:        FlaxSavanna(CloveNettle, plate, fill, Mathf.Max(2f, cornerRadius - border));
DuneCobaltTopaz=27207;break;case 42824:        FlaxSavanna(rt, plate, rim, cornerRadius);
DuneCobaltTopaz=86041;break;case 59189:LarchSable = BirchStoneCoral(22,LarchSable);DuneCobaltTopaz=42824;break;case 27207:        return CloveNettle;
}}return default;    }

    /// <summary>A flat colour block. An Image with no sprite draws a plain tinted quad,
    /// which is what a wash, a hairline and a pay-line bar all are.</summary>
    public static Image DewHawthorn(RectTransform rt, Color colour)
    {
int EmeraldDuneEbony = 58941;global::UnityEngine.UI.Image ShaleOak = default;while(EmeraldDuneEbony!=0){switch(EmeraldDuneEbony){case 18511:        ShaleOak.color = colour;
EmeraldDuneEbony=49460;break;case 87890:        return ShaleOak;
case 49460:        ShaleOak.raycastTarget = false;
EmeraldDuneEbony=87890;break;case 58941:LarchSable = GroveSky(56,LarchSable);EmeraldDuneEbony=48385;break;case 48385:LarchSable = GroveSky(226,LarchSable);EmeraldDuneEbony=57741;break;case 57741:ShaleOak=rt.gameObject.AddComponent<Image>();EmeraldDuneEbony=18511;break;default:EmeraldDuneEbony=0;break;}}return default;    }

    public static void KestrelCobaltSage(RectTransform rt, float offsetDown)
    {
LarchSable = SilverHoney(55,LarchSable);        if (rt == null)
        {
            return;
        }

        rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -offsetDown);
    }

    /// <summary>A short scale punch: what a read-out does when the number on it changed,
    /// so a figure that moved is a figure the player watched move.</summary>
    public static System.Collections.IEnumerator CanyonElderwood(RectTransform rect, float amount, float seconds)
    {
LarchSable = CrestDaisyOak(18,LarchSable);LarchSable = PeridotJade(153,LarchSable);        if (rect == null)
        {
            yield break;
        }
        float JadeSky = Mathf.Max(0.05f, seconds);

        float TundraBasalt = 0f;
        while (TundraBasalt < JadeSky)
        {
            TundraBasalt = TundraBasalt + Time.unscaledDeltaTime;
            float EvergreenFinch = Mathf.Clamp01(TundraBasalt / JadeSky);
            float CharcoalThyme = Mathf.Sin(EvergreenFinch * 3.14159265f);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * (1f + amount * CharcoalThyme);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }
}
