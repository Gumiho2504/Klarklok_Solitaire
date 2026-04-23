using UnityEngine;

namespace KhlaKhlok.Data
{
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
        }

        public SymbolVisual[] symbolVisuals;
        public Sprite tileFreeBackground;
        public Sprite tileBlockedBackground;
        public Sprite tileSelectedBackground;

        public SymbolVisual GetVisual(TileSymbol symbol)
        {
            foreach (var v in symbolVisuals)
                if (v.symbol == symbol) return v;
            return null;
        }
    }
}