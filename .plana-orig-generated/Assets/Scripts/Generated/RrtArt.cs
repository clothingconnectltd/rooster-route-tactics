using TMPro;
using UnityEngine;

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
public sealed class RrtArt : MonoBehaviour
{
    [SerializeField] private Sprite _bgSplash;

    [SerializeField] private Sprite _bgMain;

    [SerializeField] private Sprite _bgGame;

    [SerializeField] private Sprite _logo;

    [SerializeField] private Sprite _iconHome;

    [SerializeField] private Sprite _iconPause;

    [SerializeField] private Sprite _face1;

    [SerializeField] private Sprite _face2;

    [SerializeField] private Sprite _face3;

    [SerializeField] private Sprite _face4;

    [SerializeField] private Sprite _face5;

    [SerializeField] private Sprite _buttonRect;

    [SerializeField] private Sprite _buttonRound;

    [SerializeField] private Sprite _plate;

    [SerializeField] private TMP_FontAsset _font;

    public static RrtArt Instance { get; private set; }

    /// <summary>The abstract crossing mark. It carries no letters, here or anywhere.</summary>
    public Sprite Logo { get { return this._logo; } }

    public Sprite IconHome { get { return this._iconHome; } }

    public Sprite IconPause { get { return this._iconPause; } }

    /// <summary>The drawn rectangular key face. Every slab in the game is laid out at its
    /// exact aspect, so it fills its control edge to edge with no letterbox.</summary>
    public Sprite KeyFace { get { return this._buttonRect; } }

    /// <summary>The drawn round key face, worn by the two top-bar keys and by SPIN.</summary>
    public Sprite RoundFace { get { return this._buttonRound; } }

    /// <summary>The engine nine-slice every plate, chip, rail and card is cut from. A
    /// built-in sprite can never go missing, and its corner radius is a number rather than
    /// a drawing, which is what lets one kit carry the whole app.</summary>
    public Sprite Plate { get { return this._plate; } }

    public TMP_FontAsset Font { get { return this._font; } }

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
        if (face == RrtSymbols.Feather)
        {
            return this._face2;
        }

        if (face == RrtSymbols.Egg)
        {
            return this._face3;
        }

        if (face == RrtSymbols.Lantern)
        {
            return this._face4;
        }

        if (face == RrtSymbols.Crest)
        {
            return this._face5;
        }

        if (face == RrtSymbols.Wild)
        {
            return null;
        }

        return this._face1;
    }

    /// <summary>The live crossing, behind the reels.</summary>
    public Sprite BgGame { get { return this.Backdrop(this._bgGame, this._bgMain); } }

    /// <summary>The lit crossing, behind the hub and every sheet.</summary>
    public Sprite BgMain { get { return this.Backdrop(this._bgMain, this._bgGame); } }

    /// <summary>The road vanishing into haze, behind the brand card.</summary>
    public Sprite BgSplash { get { return this.Backdrop(this._bgSplash, this._bgMain); } }

    /// <summary>
    /// A picture is only worth stretching across a screen if it was really drawn as one.
    /// The splash backdrop is not on the fixed art contract, so it can come back from the
    /// spare-art stage a couple of hundred pixels wide; spread over 2400 units that is a
    /// blurry smear, and no gate catches it. Below the floor the picture is refused here
    /// and a real backdrop is used instead, so the worst case is the same road twice
    /// rather than a broken screen.
    /// </summary>
    private Sprite Backdrop(Sprite wanted, Sprite spare)
    {
        if (this.WideEnough(wanted))
        {
            return wanted;
        }

        if (this.WideEnough(spare))
        {
            return spare;
        }

        return null;
    }

    private bool WideEnough(Sprite sprite)
    {
        if (sprite == null || sprite.texture == null)
        {
            return false;
        }

        return sprite.texture.width >= RrtConfig.BackdropFloorPx;
    }

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void BindInstance()
    {
        Instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }
}
