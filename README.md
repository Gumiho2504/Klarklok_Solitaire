# Khla Khlok Mahjong — Unity Scripts

## Folder Structure

```
Assets/
└── KhlaKhlok/
    └── Scripts/
        ├── Core/
        │   ├── Tile.cs               MonoBehaviour on every tile prefab
        │   ├── BoardManager.cs       Main game controller (singleton)
        │   ├── FreeTileDetector.cs   Pure logic — free tile & match detection
        │   └── SymbolAssigner.cs     Randomise symbols, guarantee solvability
        ├── Data/
        │   ├── TileData.cs           Enums + TilePosition + TileVisualsSO
        │   └── LevelDataSO.cs        ScriptableObject for each level
        ├── Managers/
        │   ├── GameManager.cs        Scene flow, app lifecycle
        │   ├── CoinManager.cs        Coin economy (PlayerPrefs)
        │   ├── LevelManager.cs       Progression & unlock tracking
        │   ├── UIManager.cs          HUD, win/lose panels, messages
        │   ├── AudioManager.cs       SFX + BGM
        │   └── AdManager.cs          AdMob stub (rewarded + interstitial)
        └── UI/
            ├── MainMenuUI.cs         Main menu buttons + settings panel
            └── LevelSelectUI.cs      Level grid with lock/unlock display
```

---

## Quick Start

### 1. Create Scenes
Add these scenes to **Build Settings** in this order:
- `Boot` (index 0) — only GameManager lives here
- `MainMenu` (index 1)
- `LevelSelect` (index 2)
- `Game` (index 3)

### 2. Boot Scene Setup
1. Create an empty GameObject named `GameManager`.
2. Add `GameManager.cs` to it.
3. That's it — GameManager spawns all other managers automatically.

### 3. Create TileVisualsSO
1. Right-click in Project → **Create → KhlaKhlok → TileVisuals**
2. Assign a Sprite for each of the 6 symbols (Tiger, Crab, Fish, Shrimp, Rooster, Deer)
3. Assign background sprites: Free, Blocked, Selected

### 4. Create Level ScriptableObjects
1. Right-click in Project → **Create → KhlaKhlok → Level**
2. Set `levelNumber`, `difficulty`, `coinsOnComplete`
3. Populate `tilePositions` manually, OR call the static helpers:
   ```csharp
   level.tilePositions = LevelDataSO.PyramidLayout();
   level.tilePositions = LevelDataSO.TurtleLayout();
   level.tilePositions = LevelDataSO.TempleLayout();
   ```
4. Assign all levels to `LevelManager.allLevels` in order.

### 5. Tile Prefab
Create a UI prefab with this hierarchy:
```
Tile (Button + CanvasGroup + AudioSource + Tile.cs)
├── Background (Image)         ← assign to backgroundImage
├── Symbol (Image)             ← assign to symbolImage
├── SelectedHighlight (Image)  ← gold glow border, assign to selectedHighlight
└── BlockedOverlay (Image)     ← dark tint, assign to blockedOverlay
```

### 6. Game Scene Setup
1. **Canvas → BoardRoot** (RectTransform) — assign to `BoardManager.boardRoot`
2. Add `BoardManager.cs` to a GameObject, wire all serialized fields
3. Add `UIManager.cs`, wire all UI elements
4. Assign `tilePrefab` and `tileVisuals` on BoardManager

### 7. AdMob (Week 3)
1. Import **Google Mobile Ads SDK** from Package Manager
2. Open `AdManager.cs`
3. Replace `ca-app-pub-XXXXXXXX` strings with your real unit IDs
4. Uncomment the SDK call blocks (marked with `// TODO:`)

---

## Key Systems Explained

### Free Tile Detection (`FreeTileDetector.cs`)
A tile is **free** if:
1. No tile occupies any cell at `(x±1, y±1, z+1)` — nothing on top
2. At least one horizontal neighbour is empty: `(x-1, y, z)` OR `(x+1, y, z)`

### Symbol Assignment (`SymbolAssigner.cs`)
- Builds a pool of symbol pairs to fill the tile count exactly
- Shuffles with Fisher-Yates
- Verifies ≥1 free matching pair exists — retries up to 50 times
- Fallback: forces the top two free tiles to share a symbol

### Combo System (`BoardManager.cs`)
- `comboCount` increments on each consecutive match
- At `comboBonusAt` (default 3) hits, bonus coins added per match
- Resets when a wrong pair is selected

### Undo (`BoardManager.cs` + `CoinManager.cs`)
- Stores `UndoRecord { tileA, tileB }` on a stack after each match
- Undo restores both tiles, re-activates their GameObjects, resets alpha/scale
- Costs `undoCost` coins; capped at `maxUndos` history entries

---

## Color Reference (GDD)
| Use            | Hex       |
|----------------|-----------|
| Primary gold   | #D4AF37   |
| Dark green     | #1B5E20   |
| Brown          | #4E342E   |
| Tile face      | #F5E6B8   |
| Tile shadow    | #7A5A0A   |

---

## Monetization Checklist
- [x] Rewarded ad → coins (`AdManager.ShowRewardedForCoins`)
- [x] Rewarded ad → free hint (`AdManager.ShowRewardedForHint`)
- [x] Interstitial after level (`AdManager.TryShowInterstitial`)
- [x] In-app coin earn via gameplay
- [ ] IAP coin packs (add Unity IAP package + extend CoinManager)
# Klarklok_Solitaire
