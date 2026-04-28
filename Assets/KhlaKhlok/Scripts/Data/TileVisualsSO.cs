using KhlaKhlok.Data;
using UnityEngine;

[CreateAssetMenu(fileName = "TileVisuals", menuName = "KhlaKhlok/TileVisuals")]
public class TileVisualsSO : ScriptableObject
{
    [System.Serializable]
    public class SymbolVisual
    {
        public TileSymbol symbol;
        public Sprite sprite;
        public string khmerName;
        public string englishName;
        public Color accentColor = Color.white;
    }

    [Header("Symbol Sprites")]
    public SymbolVisual[] symbolVisuals;

    [Header("Classic Mode Symbols")]
    public SymbolVisual[] classicSymbolVisuals;

    [Header("Tile Backgrounds — Normal Mode")]
    public Sprite tileFreeBackground;
    public Sprite tileBlockedBackground;
    public Sprite tileSelectedBackground;
    public Sprite tileHintBackground;

    [Header("Tile Backgrounds — Classic Mode")]
    public Sprite classicFreeBackground;
    public Sprite classicBlockedBackground;
    public Sprite classicSelectedBackground;
    public Sprite classicHintBackground;

    public SymbolVisual GetVisual(TileSymbol symbol, bool classicMode = false)
    {
        var visuals = classicMode ? classicSymbolVisuals : symbolVisuals;
        if (visuals == null) return null;
        
        foreach (var v in visuals)
            if (v.symbol == symbol) return v;
        return null;
    }

    public Sprite GetBackground(TileState state, bool classicMode = false)
    {
        if (classicMode)
        {
            return state switch
            {
                TileState.Selected => classicSelectedBackground,
                TileState.Blocked => classicBlockedBackground,
                _ => classicFreeBackground
            };
        }
        return state switch
        {
            TileState.Selected => tileSelectedBackground,
            TileState.Blocked => tileBlockedBackground,
            _ => tileFreeBackground
        };
    }
}