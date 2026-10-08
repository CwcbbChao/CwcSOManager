# Cwc SO Manager

<p align="left">
  <img src="https://img.shields.io/badge/Unity-2021.3+-blue.svg" alt="Unity 2021.3+" />
  <img src="https://img.shields.io/badge/UI_Toolkit-Powered-orange.svg" alt="UI Toolkit" />
  <img src="https://img.shields.io/badge/License-Cwc_Tools_Public_License_1.0-green.svg" alt="License" />
  <img src="https://img.shields.io/badge/PRs-welcome-brightgreen.svg" alt="PRs Welcome" />
</p>

`CwcSOManager` is a high-performance, full-featured **ScriptableObject (SO) modern visual workspace and tabular editor** designed specifically for Unity developers.

During medium-to-late stage game development, game data configurations (such as character attributes, skill stats, equipment values, loot tables, audio databases, etc.) typically accumulate hundreds or thousands of ScriptableObject instances. Managing scattered assets in project folders often introduces major workflow bottlenecks: **difficult multi-file searching, lack of side-by-side comparison, repetitive clicks in the Inspector, and lack of intuitive tabular editing.**

Built from the ground up on Unity's modern **UI Toolkit** architecture, `CwcSOManager` provides an adaptive three-pane workspace (category tree, data table, and multi-selection Inspector) to make mass ScriptableObject management as efficient, intuitive, and enjoyable as a spreadsheet.

---

## 🌟 Key Features

### 1. 🗂️ Infinite-Tier Category Folding Tree
- **Zero Configuration Overhead**: Simply tag your ScriptableObject class with `[CwcSOManageable("Path/SubPath")]` to automatically construct a hierarchical folding tree in the left pane.
- **Real-time Global Filtering**: Integrated real-time search box dynamically filters types or directories with fuzzy matching and auto-expands matching nodes.

### 2. ⚡ MultiColumnListView High-Performance Tabular Editing
- **Zero Lag on Large Datasets**: Built on UI Toolkit's native `MultiColumnListView`, supporting item virtualization and view-recycling. Scrolling remains buttery-smooth at 60+ FPS even with thousands of assets.
- **Aggressive Reflection Caching**: Leverages `UnityEditor.TypeCache` and an internal column metadata cache to eliminate assembly-wide reflection. Column sorting pre-resolves field comparators to avoid reflection overhead during comparison loops.

### 3. 🔄 Reactive Bidirectional Data Binding
- **Instant Persistence**: Table cells are bound directly to `SerializedProperty`. Field edits write back instantly to the asset and mark it dirty for disk persistence.
- **Debounced Low-Frequency Updates**: Background synchronization runs on a 200ms throttle loop with zero heap allocation (Zero GC Alloc), ensuring responsive editing without frame drops or GC spikes.

### 4. 🖼️ Large Media Previews & Direct Drag-and-Drop
- **High-Definition Previews**: Tag fields with `[CwcSOPreview(size: 40)]` to render Sprite or Texture2D assets in custom sizes directly inside table cells.
- **Intuitive Drag & Drop**: Drag texture assets directly from the Unity Project window into table cells.
- **Smart Asset Deconstruction**: Automatically adapts formats between Sprite sub-assets and Texture2D parent assets.

### 5. ✏️ Inline Cell Renaming
- **In-Place Editing**: Double-click an asset name cell or press `F2` to trigger an inline rename field.
- **Sanitization & Safety**: Validates illegal file characters, applies modifications via `AssetDatabase.RenameAsset`, and supports `Enter` (commit) or `Esc` (cancel).

### 6. ⌨️ Native Hotkeys & Contextual Menu
- **Native Editor Shortcuts**:
  - `Ctrl+A` / `Cmd+A`: Select all displayed assets.
  - `Ctrl+D` / `Cmd+D`: Batch duplicate selected assets (`_Copy`).
  - `Delete` / `Backspace`: Batch safe deletion with confirmation prompt.
  - `Space`: Highlight and ping the selected asset in the Project window.
  - `Column Header Click`: Toggle ascending / descending sorting.
- **Rich Context Menu**: Right-click empty spaces or rows to create, duplicate, rename, ping, copy asset paths, and delete.

### 7. 🎛️ Three-Pane Layout & Multi-Selection Inspector
- **Native Inspector Integration**: The right pane embeds Unity's native multi-selection Editor container, enabling batch property modification across multiple instances simultaneously.
- **Synchronized Global Selection**: Table selection synchronizes with `Selection.objects` to seamlessly integrate with Project and Scene views.

### 8. 📦 Batch Asset Organization & Empty Folder Cleanup
- **Standardized Storage Paths**: Configure `assetsFolder` in attributes or override default save paths per type in the window.
- **One-Click Organization**: Execute `Organize Assets` or `Tools/CwcSOManager/Organize All Assets` to automatically migrate scattered SO assets into their designated directories and recursively clean up empty folders under `Assets/Data`.

---

## 🔧 Installation

### Option 1: Via Unity Package Manager (Recommended)
1. Open Unity and navigate to `Window` -> `Package Manager`.
2. Click the `+` icon in the top-left corner and choose `Add package from git URL...`.
3. Paste the following Git URL and click `Add`:
   ```text
   https://github.com/CwcbbChao/CwcSOManager.git
   ```

### Option 2: Via `Packages/manifest.json`
Add the dependency to your project's `Packages/manifest.json`:
```json
{
  "dependencies": {
    "com.cwcbb.cwc-somanager": "https://github.com/CwcbbChao/CwcSOManager.git",
    ...
  }
}
```

---

## 🚀 Quick Start

### 1. Define Your Configuration Class
Import `CwcSOManager` and annotate your `ScriptableObject`:

```csharp
using UnityEngine;
using CwcSOManager;

namespace MyGame.Config
{
    [CwcSOManageable(path: "GameSystem/Equipment/Weapons", assetsFolder: "Assets/GameData/Weapons")]
    public class WeaponConfigSO : ScriptableObject
    {
        [Header("Basic Info")]
        [CwcSOColumn(displayName: "Weapon ID", width: 90)]
        public int id;

        [CwcSOColumn(displayName: "Attack Power", width: 80)]
        public float attackPower;

        [CwcSOColumn(displayName: "Crit Rate", width: 80)]
        [Range(0f, 1f)]
        public float critRate;

        [Header("Visuals")]
        [CwcSOPreview(size: 40)]
        public Sprite icon;

        [CwcSOColumn(displayName: "Prefab", width: 140)]
        public GameObject weaponPrefab;

        [CwcSOColumn(displayName: "Description", width: 180)]
        [TextArea(1, 3)]
        public string description;
    }
}
```

### 2. Attribute Reference

| Attribute | Target | Parameter | Description |
| :--- | :--- | :--- | :--- |
| `[CwcSOManageable]` | Class | `path` | Tree hierarchy path separated by `/` (e.g. `"Characters/Enemies/Boss"`). Defaults to `"未分类"` |
| | | `assetsFolder` | Default relative folder for newly created assets (e.g. `"Assets/Data/Enemies"`). If empty, defaults to `Assets/Data/{path}/{TypeName}` |
| `[CwcSOColumn]` | Field | `displayName` | Table column header title. If `null`, uses the variable name |
| | | `width` | Column width in pixels. Defaults to `100f` |
| `[CwcSOPreview]` | Field | `size` | Width and height for image preview thumbnail. Defaults to `40f`. Supports `Sprite` and `Texture2D` |

### 3. Open the Workspace Window
In Unity top menu bar, select:
`Tools` -> `CwcSOManager` -> `Open Manager Window`

---

## ⌨️ Hotkeys & Operations Cheat Sheet

| Operation / Key | Context | Description |
| :--- | :--- | :--- |
| `Double Click` / `F2` | Name Column | Triggers inline rename. `Enter` to commit, `Esc` to cancel |
| `Ctrl + A` / `Cmd + A` | Table View | Selects all instances matching the current filter |
| `Ctrl + D` / `Cmd + D` | Table View | Duplicates selected asset(s) with `_Copy` suffix |
| `Delete` / `Backspace` | Table View | Deletes selected asset(s) after confirmation dialog |
| `Space` | Table View | Highlights and pings the asset in the Project window |
| `Header Click` | Column Header | Toggles column sorting order (Ascending / Descending) |
| `Drag & Drop` | Preview Cell | Drag image files from Project window directly into the cell |
| `Right Click` | Table / Row | Opens contextual menu for Create, Duplicate, Rename, Ping, Copy Path, and Delete |

---

## ⚙️ Architecture & Performance

1. **Virtual DOM & Cell Recycling**:
   Powered by UI Toolkit's virtualized rendering, only visible rows are drawn, dramatically saving memory and ensuring zero scroll stutter.
2. **TypeCache & Reflection Caching**:
   Scans manageable types with `TypeCache` once upon domain reload and caches reflected column metadata in static dictionaries.
3. **Zero GC Loop**:
   Throttled 200ms update loop with reusable collection buffers eliminates frame-by-frame GC allocations during editing and typing.

---

## 📄 License

This software is licensed under the **CWC TOOLS PUBLIC LICENSE 1.0 (SOURCE-AVAILABLE, FREE FOR END PRODUCTS)**:

- **Free for End Products**: You are granted a perpetual, royalty-free license to use this software in any personal or commercial game or interactive product.
- **Source-Available**: You may inspect, modify, and adapt the source code within your internal projects.
- **No Standalone Redistribution**: You may NOT redistribute, sublicense, resell, or host this software as a standalone development tool, asset pack, or editor plugin on any public store (including Unity Asset Store, GitHub, npm, etc.).

For full terms and legal conditions, please see the [LICENSE](LICENSE) file.
