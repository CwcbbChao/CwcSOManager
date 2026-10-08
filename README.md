# Cwc SO Manager

<p align="left">
  <img src="https://img.shields.io/badge/Unity-2021.3+-blue.svg" alt="Unity 2021.3+" />
  <img src="https://img.shields.io/badge/UI_Toolkit-Powered-orange.svg" alt="UI Toolkit" />
  <img src="https://img.shields.io/badge/License-Cwc_Tools_Public_License_1.0-green.svg" alt="License" />
  <img src="https://img.shields.io/badge/PRs-welcome-brightgreen.svg" alt="PRs Welcome" />
</p>

`CwcSOManager` 是一个专为 Unity 开发者设计的高性能、全功能 **ScriptableObject (SO) 现代化可视化工作台与表格编辑器**。

在游戏研发中后期，配置数据（角色属性、技能配置、装备数值、掉落表、音效等）通常会产生数百乃至数千个 ScriptableObject 实例。散落在各个文件夹中的资产往往面临**难以快速检索、无法多维对比、批量查看需反复点击 Inspector、缺少直观表格视图**等痛点。

`CwcSOManager` 基于 Unity 新一代 **UI Toolkit** 架构彻底打造，提供自适应的三栏工作台（分类树、数据表格、多选属性面板），将海量数据配置管理变得如电子表格般高效、直观且优雅。

---

## 🌟 核心特性 (Key Features)

### 1. 🗂️ 无限层级分类折叠树 (Infinite-Tier Category Tree)
- **零配置侵入**：只需在目标 SO 类上添加 `[CwcSOManageable("路径/层级")]` 特性，工具即可自动将其构建为左侧树形目录。
- **实时全局过滤**：内置即时搜索过滤框，输入关键字实时模糊匹配类型或目录，并自动级联展开命中节点。

### 2. ⚡ MultiColumnListView 虚拟化高性能数据表格
- **大数据量零卡顿**：中间主视图基于 UI Toolkit 原生 `MultiColumnListView` 开发，支持列表项懒加载与虚拟化复用，即使拥有上千个 SO 实例，滚动仍然丝滑流畅。
- **极致反射优化**：全面集成 `UnityEditor.TypeCache` 与列元数据强缓存字典，杜绝高频全程序集反射；列头排序时预先解析反射比较器，消除比较循环中的性能抖动。

### 3. 🔄 响应式双向数据绑定 (Bidirectional Data Binding)
- **即时修改与标脏**：单元格深度绑定 `SerializedProperty`，在表格中修改数值立即写回 SO 资产并自动标记 `SetDirty` 与持久化。
- **低频防抖更新**：后台统一采用 200ms 限频批量更新机制，彻底杜绝输入与滚动时的垃圾内存分配（Zero GC Alloc），告别编辑卡顿。

### 4. 🖼️ 多媒体大图缩略预览与拖拽赋值 (Drag & Drop Previews)
- **大图缩略图**：通过 `[CwcSOPreview(size: 40)]` 特性，单元格可直接以设定尺寸高清展示 Sprite 或 Texture2D。
- **直观拖拽**：支持直接从 Unity Project 窗口中将图片拖拽至表格单元格完成赋值。
- **智能解构兼容**：内置智能格式适配，无论拖入的是单独的 Sprite 子资产还是完整的 Texture2D 图片，均能自动识别与赋值。

### 5. ✏️ 就地行内重命名 (Inline Rename)
- **快速就地编辑**：双击资产名称单元格，或选中后按下 `F2`，即可直接在表格单元格内唤起编辑框。
- **安全校验**：自动校验非法文件名字符，按 `Enter` 提交重命名，按 `Esc` 或失焦安全取消/保存，底层通过 `AssetDatabase` 进行原子化重命名。

### 6. ⌨️ 原生快捷键与上下文菜单 (Hotkeys & Context Menu)
- **原生操作手感**：
  - `Ctrl+A` / `Cmd+A`：全选表格数据；
  - `Ctrl+D` / `Cmd+D`：批量为选中的一个或多个资产创建副本（`_Copy`）；
  - `Delete` / `Backspace`：批量安全删除（附带防误触确认对话框）；
  - `Space`：快速在 Project 视窗中定位与高亮（Ping）当前资产；
  - 表头单击：自定义升序/降序实时排序列。
- **多功能右键菜单**：在空白区域或选中行上右击，支持新建、复制、重命名、定位、复制资产相对路径等常用指令。

### 7. 🎛️ 三栏联动与多选 Inspector 属性面板
- **原生 Inspector 桥接**：右侧检查器完美集成 Unity 原生多选 Editor 绘制，支持同时选中多个实例进行批量属性修改。
- **全局 Selection 同步**：表格中选中的对象会实时同步到 Unity 全局 `Selection.objects`，与 Project 视图、Scene 视图无缝协同。

### 8. 📦 一键资产智能归位与空文件夹清理 (Batch Organization)
- **标准化存储路径**：可在特性中配置 `assetsFolder`，或在界面中为每个类型指定默认保存路径。
- **一键整理**：点击 `Organize Assets` 或 `Tools/CwcSOManager/Organize All Assets`，自动将散落在项目各处的该类资产安全迁移至标准目录，并自动递归清理 `Assets/Data` 下遗留的空文件夹。

---

## 🔧 安装方法 (Installation)

### 方式一：通过 Package Manager (推荐)
1. 在 Unity 编辑器顶部菜单中打开 `Window` -> `Package Manager`。
2. 点击左上角 `+` 号按钮，选择 `Add package from git URL...`。
3. 输入以下仓库地址并点击 `Add`：
   ```text
   https://github.com/CwcbbChao/CwcSOManager.git
   ```

### 方式二：修改 `Packages/manifest.json`
在您的项目根目录 `Packages/manifest.json` 的 `dependencies` 节点中加入：
```json
{
  "dependencies": {
    "com.cwcbb.cwc-somanager": "https://github.com/CwcbbChao/CwcSOManager.git",
    ...
  }
}
```

---

## 🚀 快速上手 (Quick Start)

### 1. 声明数据配置类
在您的 `ScriptableObject` 数据类中引入命名空间 `CwcSOManager`，并添加对应特性：

```csharp
using UnityEngine;
using CwcSOManager;

namespace MyGame.Config
{
    // 标记为受管类型，声明其在左侧树中的分类路径，以及新建时的默认存放路径
    [CwcSOManageable(path: "游戏系统/装备系统/武器", assetsFolder: "Assets/GameData/Weapons")]
    public class WeaponConfigSO : ScriptableObject
    {
        [Header("基础信息")]
        [CwcSOColumn(displayName: "武器编号", width: 90)]
        public int id;

        [CwcSOColumn(displayName: "攻击力", width: 80)]
        public float attackPower;

        [CwcSOColumn(displayName: "暴击率", width: 80)]
        [Range(0f, 1f)]
        public float critRate;

        [Header("视觉资源")]
        [CwcSOPreview(size: 40)]
        public Sprite icon;

        [CwcSOColumn(displayName: "武器预制体", width: 140)]
        public GameObject weaponPrefab;

        [CwcSOColumn(displayName: "描述文本", width: 180)]
        [TextArea(1, 3)]
        public string description;
    }
}
```

### 2. 特性参数说明

| 特性名 | 目标 | 参数 | 说明 |
| :--- | :--- | :--- | :--- |
| `[CwcSOManageable]` | 类 (Class) | `path` | 分类折叠层级路径，用 `/` 分隔（如 `"角色/敌人/Boss"`），默认 `"未分类"` |
| | | `assetsFolder` | 该类资产保存的默认相对路径（如 `"Assets/Data/Enemies"`）。若留空，默认存放在 `Assets/Data/{path}/{TypeName}` |
| `[CwcSOColumn]` | 字段 (Field) | `displayName` | 数据表中该列显示的表头标题，为 `null` 时默认使用变量名 |
| | | `width` | 数据表中该列的默认像素宽度，默认 `100f` |
| `[CwcSOPreview]` | 字段 (Field) | `size` | 缩略图大图渲染的宽高尺寸，默认 `40f`。支持 `Sprite` 与 `Texture2D` |

### 3. 打开管理窗口
在 Unity 菜单栏点击：
`Tools` -> `CwcSOManager` -> `Open Manager Window`
即可呼出管理工作台。

---

## ⌨️ 快捷键与操作速查 (Cheat Sheet)

| 操作 / 快捷键 | 作用范围 | 功能说明 |
| :--- | :--- | :--- |
| `双击名称` / `F2` | 表格资产名称列 | 激活就地行内重命名输入框，按回车提交，按 Esc 取消 |
| `Ctrl + A` / `Cmd + A` | 数据表格 | 全选当前分类下的全部筛选实例 |
| `Ctrl + D` / `Cmd + D` | 数据表格 | 批量为选中的资产创建副本文件 |
| `Delete` / `Backspace` | 数据表格 | 批量安全删除选中的资产（弹出二次确认提示） |
| `Space` | 数据表格 | 在 Project 项目视图中即时定位并高亮高亮对应资产文件（Ping） |
| `单击表头` | 表格列头 | 触发按该列数值进行升序/降序排列 |
| `拖拽外部图片` | 缩略图单元格 | 直接将 Project 视窗中的 Sprite 或 Texture 拖入单元格进行赋值 |
| `鼠标右键` | 表格空白 / 数据行 | 唤出上下文菜单（新建、重命名、复制、定位、复制相对路径、删除等） |

---

## ⚙️ 架构与性能考量 (Architecture & Engineering)

1. **虚拟化渲染 (Virtualization)**：
   基于 UI Toolkit 的虚拟 DOM 和复用机制，只有屏幕可视区域内的单元格才会被实例化并更新样式，内存占用小、滑动无卡顿。
2. **反射强缓存 (Reflection Caching)**：
   通过 `TypeCache` 一次性索引受管类型，并将字段属性保存在静态字典中。列头排序支持原生比较器预解析，杜绝了每帧或排序循环中的重复反射开销。
3. **消除 GC 抖动 (Zero GC Alloc on Update)**：
   采用限频更新循环（200ms）并复用成员集合，避免后台检测与属性脏标记检测过程中的高频临时对象堆分配。

---

## 📄 用户许可协议 (License)

本项目采用 **CWC TOOLS PUBLIC LICENSE 1.0 (SOURCE-AVAILABLE, FREE FOR END PRODUCTS)** 开源可用商业协议：

- **终极产品完全免费 (Free for End Products)**：
  您可以将本工具自由用于任何个人、商业或企业级最终游戏、互动应用或多媒体产品的开发与制作，**完全免费且无需向作者支付任何版税或授权费用**。
- **源码可用与自由定制 (Source-Available & Modifiable)**：
  您可以在您的内部项目中自由查看、学习、调试与修改本插件源码。
- **开发工具再分发限制 (Redistribution Restrictions)**：
  严禁将本插件（或其修改版本）作为独立的开发工具、资产包、SDK 或编辑器扩展进行二次销售、分发、转授权，或公开发布至任何公共商店（包括但不限于 Unity Asset Store、GitHub、npm 等）。

完整协议条款请参阅 [LICENSE](LICENSE) 文件。
