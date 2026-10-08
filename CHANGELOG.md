# 更新日志 (Changelog)

所有关键版本的更新记录都将在此文档中记载。本项目遵循 [语义化版本规范 (Semantic Versioning)](https://semver.org/lang/zh-CN/)。

---

## [1.1.0] - 2026-10-08

### 🚀 重大重构与特性增强 (Major Refactoring & Features)
- **UI Toolkit 现代化三栏工作台**：
  - 窗口由旧版 IMGUI 彻底重构为 Unity 现代 **UI Toolkit** 架构，提供自适应的三栏分割布局（左侧分类多叉树、中间高性能数据表格、右侧属性检查器）。
  - 支持记录并自适应持久化分割线位置（`EditorPrefs`）。
- **MultiColumnListView 延迟虚拟化表格**：
  - 中间数据表格基于 `MultiColumnListView` 开发，支持海量数据虚拟化加载与渲染，彻底解决大型项目数千个 SO 实例时的滑动掉帧问题。
- **反射与扫描极致优化**：
  - 改用 `UnityEditor.TypeCache` 极速扫描 `[CwcSOManageable]`，杜绝逐程序集全反射。
  - 增加 `_columnCache` 强缓存与排序比较键反射预解析，彻底消除了列排序卡顿与排序比较循环中的反射开销。
- **多媒体缩略图预览与拖拽赋值 (Drag & Drop)**：
  - 引入自定义 `CwcPreviewElement` 组件，标记 `[CwcSOPreview]` 的 Sprite / Texture2D 字段支持实时大图缩略展示。
  - 支持直接将 Project 窗口中的图片资源拖入单元格完成赋值，内置智能类型转换与解构（Sprite ↔ Texture2D 自动兼容）。
- **就地行内重命名 (Inline Rename)**：
  - 支持双击资产名称单元格或按 `F2` 进入就地重命名状态；
  - 支持非法文件名字符校验拦截，按 `Enter` 提交、`Esc` 或失焦自动取消/提交，实时通过 `AssetDatabase` 安全重命名并同步。
- **快捷键系统与原生操作体验**：
  - 支持 `Ctrl+A` / `Cmd+A` 全选；
  - 支持 `Ctrl+D` / `Cmd+D` 批量生成资产副本；
  - 支持 `Delete` / `Backspace` 批量删除并弹出安全确认提示；
  - 支持 `Space` 在 Project 视窗中即时定位与高亮（Ping）资产；
  - 完善右键上下文菜单（Contextual Menu），涵盖创建、复制、重命名、定位、路径复制、删除等。
- **双向数据绑定与 GC 消除**：
  - 单元格基于 `PropertyField` 与 `SerializedProperty` 双向数据绑定，支持实时写回。
  - 编辑器 `Update` 采用 200ms 限频批量刷新与复用列表对象，彻底消除高频 GC 垃圾分配。
- **一键资产智能整理与归位 (Batch Organization)**：
  - 增加菜单项 `Tools/CwcSOManager/Organize All Assets` 与工具栏 `Organize Assets` 按钮；
  - 支持根据类型声明路径一键将零散资产批量归拢迁移至默认目录，并自动递归扫描清理 `Assets/Data` 下的无用空文件夹。
- **用户协议对齐**：
  - 开源许可协议全面更新对齐为 `CWC TOOLS PUBLIC LICENSE (SOURCE-AVAILABLE, FREE FOR END PRODUCTS) 1.0`。

---

## [1.0.0] - 2026-06-19

### ✨ 初始发布 (Initial Release)
- 提供基础的 `[CwcSOManageable]` 特性支持多级折叠层级分类。
- 提供 `[CwcSOColumn]` 与 `[CwcSOPreview]` 特性声明数据列与预览。
- 提供基础编辑器管理窗口与多实例创建功能。
