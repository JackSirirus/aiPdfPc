// SPDX-License-Identifier: AGPL-3.0-only
// Copyright (C) 2026 AIPDF contributors
// V7：经典办公桌面 PDF 阅读器 Ribbon 分组工具栏视图模型（纯数据驱动，UI 无关可单测）。
// 7 大分类（开始 / 批注 / 页面 / 编辑 / 转换 / 保护 / 视图），全部动作直连宿主既有命令与 36 工具。
using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AIPDF.Windows.ViewModels;

/// <summary>Ribbon 单个功能按钮项。</summary>
/// <param name="ActionId">唯一动作标识（工具类统一为 <c>tool:&lt;id&gt;</c>；阅读器动作如 <c>reader.hand</c>）。</param>
/// <param name="Label">按钮下方简短中文标签。</param>
/// <param name="Glyph">Segoe MDL2 Assets 图标字符。</param>
/// <param name="ToolTip">悬停提示（含快捷键或用途）。</param>
/// <param name="ToolId">若对应 catalog 工具则填工具 id（供单测核验存在性）。</param>
public sealed record RibbonActionItem(
    string ActionId,
    string Label,
    string Glyph,
    string ToolTip,
    string? ToolId = null);

/// <summary>Ribbon 工具带内的功能分组（组间以细竖线分隔）。</summary>
public sealed record RibbonGroupItem(string Title, IReadOnlyList<RibbonActionItem> Actions);

/// <summary>Ribbon 顶部分类标签页。</summary>
public sealed record RibbonTabItem(string Id, string Title, IReadOnlyList<RibbonGroupItem> Groups);

/// <summary>Ribbon 分组工具栏状态机：分类切换、工具带折叠/展开、动作分发。</summary>
public sealed partial class RibbonToolbarViewModel : ObservableObject
{
    public RibbonToolbarViewModel()
    {
        Tabs = BuildTabs();
        _selectedTab = Tabs[0];
    }

    /// <summary>全部 7 大分类 Tab。</summary>
    public IReadOnlyList<RibbonTabItem> Tabs { get; }

    /// <summary>当前激活分类。</summary>
    [ObservableProperty]
    private RibbonTabItem _selectedTab;

    /// <summary>工具带是否收起（收起时仅保留分类 Tab 行，点击任意分类自动展开）。</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CollapseGlyph))]
    [NotifyPropertyChangedFor(nameof(CollapseToolTip))]
    private bool _isCollapsed;

    /// <summary>收起/展开按钮图标。</summary>
    public string CollapseGlyph => IsCollapsed ? "\uE70D" : "\uE70E";

    /// <summary>收起/展开按钮提示。</summary>
    public string CollapseToolTip => IsCollapsed ? "展开功能区工具栏" : "收起功能区工具栏";

    /// <summary>选中分类（若当前处于收起态，自动展开工具带）。</summary>
    [RelayCommand]
    public void SelectTab(RibbonTabItem? tab)
    {
        if (tab is null)
        {
            return;
        }

        SelectedTab = tab;
        if (IsCollapsed)
        {
            IsCollapsed = false;
        }
    }

    /// <summary>切换工具带折叠状态。</summary>
    [RelayCommand]
    public void ToggleCollapse() => IsCollapsed = !IsCollapsed;

    private static RibbonActionItem ToolAction(string toolId, string label, string glyph, string tip)
        => new($"tool:{toolId}", label, glyph, tip, toolId);

    private static IReadOnlyList<RibbonTabItem> BuildTabs() =>
    [
        new("home", "开始",
        [
            new("文件",
            [
                new("app.open", "打开", "\uE8E5", "打开 PDF 文档（新建标签）"),
                new("app.print", "打印", "\uE749", "打印当前文档 (Ctrl+P)"),
                new("app.search", "搜索", "\uE721", "全文搜索与跨文档检索 (Ctrl+F)"),
                new("app.palette", "命令", "\uE756", "打开命令面板快速检索 (Ctrl+K)"),
            ]),
            new("浏览",
            [
                new("reader.hand", "手形/选择", "\uE7C9", "切换手形平移 / 划词选择模式 (H)"),
                new("reader.zoomOut", "缩小", "\uE71F", "缩小页面视图"),
                new("reader.zoomIn", "放大", "\uE8A3", "放大页面视图"),
                new("reader.fitWidth", "适宽", "\uE9A6", "适应页面宽度"),
                new("reader.fitPage", "适页", "\uE740", "适应整页显示"),
                new("reader.spread", "单/双页", "\uE8F1", "切换单页 / 双页对开视图"),
            ]),
            new("常用",
            [
                new("reader.bookmark", "加书签", "\uE728", "收藏当前页为书签 (Ctrl+B)"),
                new("reader.eyecare", "护眼色", "\uE790", "循环切换护眼纸色：原色 / 羊皮纸 / 豆沙绿"),
                new("app.settings", "设置", "\uE713", "打开应用设置 (Ctrl+,)"),
            ]),
        ]),

        new("annotate", "批注",
        [
            new("标记与绘制",
            [
                new("reader.draw.ink", "手写", "\uE76D", "自由手写画笔批注（再次点击或按 Esc 退出）"),
                new("reader.draw.square", "矩形", "\uE739", "在页面拖拽绘制矩形框批注"),
                new("reader.draw.circle", "圆形", "\uEA3A", "在页面拖拽绘制椭圆/圆形批注"),
                new("reader.draw.line", "直线", "\uE94F", "在页面拖拽绘制直线批注"),
                new("reader.draw.arrow", "箭头", "\uE72A", "在页面拖拽绘制箭头批注"),
                new("reader.draw.stamp", "图章", "\uE734", "盖预置图章或自定义图片图章"),
                new("reader.bookmark", "收藏页", "\uE728", "将当前页加入书签 (Ctrl+B)"),
            ]),
            new("导出与审阅",
            [
                new("annot.exportXfdf", "导出 XFDF", "\uEDE1", "将文档全部批注导出为标准 XFDF 文件"),
                new("annot.exportSummary", "批注摘要", "\uE8A5", "导出包含所有批注的 PDF 摘要文档"),
            ]),
            new("辅助",
            [
                new("reader.speech", "朗读", "\uE767", "使用系统语音朗读当前页面文本"),
                new("panel.bookmarks", "书签栏", "\uE82D", "打开左侧书签面板"),
            ]),
        ]),

        new("page", "页面",
        [
            new("组织",
            [
                ToolAction("organize", "排列页面", "\uE80A", "调整页面顺序、重复或挑选页面"),
                ToolAction("rotate", "旋转页面", "\uE7AD", "顺时针旋转指定页面"),
                ToolAction("extract", "提取页面", "\uE8C8", "提取指定页生成新 PDF"),
                ToolAction("remove", "删除页面", "\uE74D", "删除不需要的页面"),
            ]),
            new("合并与拆分",
            [
                ToolAction("merge", "合并 PDF", "\uE8F9", "把多份 PDF 合并为一份"),
                ToolAction("split", "拆分 PDF", "\uE8C6", "按页码范围或逐页拆分 PDF"),
            ]),
            new("排版",
            [
                ToolAction("nup", "多页合一", "\uE809", "将多页按 2/4/6/9 网格拼合到同一张纸"),
                ToolAction("resize_pages", "统一尺寸", "\uE744", "把混杂大小的页面等比居中缩放到统一纸张"),
                ToolAction("insert_blank", "插空白页", "\uE710", "在首页、末页或指定页前后插入空白纸张"),
                ToolAction("crop", "裁剪页面", "\uE7A8", "裁剪保留页面关键区域"),
            ]),
        ]),

        new("edit", "编辑",
        [
            new("内容",
            [
                ToolAction("edit", "编辑内容", "\uE70F", "添加文字、图片、矩形与高亮"),
                ToolAction("forms", "PDF 表单", "\uE9D5", "创建交互表单字段或填写现有表单"),
                ToolAction("numbers", "添加页码", "\uE8EC", "为长文档批量添加页码"),
                ToolAction("header_footer", "页眉页脚", "\uE8A5", "批量添加页眉、页脚与细分割线"),
                ToolAction("watermark", "添加水印", "\uE81E", "添加文字或图片水印"),
            ]),
            new("优化与识别",
            [
                ToolAction("ocr", "OCR 识别", "\uE8B3", "使用系统 OCR 让扫描件可搜索可复制"),
                ToolAction("compress", "压缩 PDF", "\uE73F", "减小 PDF 体积便于分享"),
                ToolAction("flatten", "展平 PDF", "\uE81E", "将批注与交互表单固化为静态页面内容"),
                ToolAction("repair", "修复 PDF", "\uE90F", "尝试修复损坏的 PDF 文档结构"),
            ]),
        ]),

        new("convert", "转换",
        [
            new("PDF 导出",
            [
                ToolAction("pdf_to_word", "转 Word", "\uE8A5", "PDF 转换为可编辑 Word 文档"),
                ToolAction("pdf_to_excel", "转 Excel", "\uE80A", "提取 PDF 表格到 Excel"),
                ToolAction("pdf_to_ppt", "转 PPT", "\uE8A1", "PDF 转换为 PowerPoint 演示文稿"),
                ToolAction("pdf_to_images", "转图片", "\uEB9F", "逐页导出图片或提取内嵌图片"),
                ToolAction("pdf_to_long_image", "转长图", "\uE8B9", "将多个页面垂直拼接为一张长图"),
                ToolAction("markdown", "转 Markdown", "\uE8C4", "将 PDF 转为 Markdown 笔记"),
                ToolAction("pdfa", "转 PDF/A", "\uE7B8", "生成长期归档标准 PDF/A"),
            ]),
            new("创建与翻译",
            [
                ToolAction("images_to_pdf", "图片转 PDF", "\uE91B", "把多张图片装订为 PDF"),
                ToolAction("word_to_pdf", "Word 转 PDF", "\uE8A5", "将 Word 文档转换为 PDF"),
                ToolAction("html_to_pdf", "网页转 PDF", "\uE774", "将本地 HTML 或网址保存为 PDF"),
                ToolAction("translate_batch", "批量翻译", "\uE8C1", "使用本地或云端模型批量翻译 PDF"),
                ToolAction("workflow", "工作流程", "\uE9D9", "串联多步 PDF 操作一键批处理"),
            ]),
        ]),

        new("protect", "保护",
        [
            new("安全与权限",
            [
                ToolAction("protect", "PDF 加密", "\uE72E", "使用 AES-256 设置打开与权限密码"),
                ToolAction("unlock", "PDF 解锁", "\uE785", "使用已知密码移除文档保护"),
                ToolAction("redact", "永久遮盖", "\uE8D7", "永久擦除敏感文字、图片与元数据"),
            ]),
            new("签审与核对",
            [
                ToolAction("sign", "可视签名", "\uEE56", "放置手写、姓名或图片签名"),
                ToolAction("compare", "文档比较", "\uE8AB", "并排比较两份 PDF 的视觉与文字差异"),
            ]),
        ]),

        new("view", "视图",
        [
            new("导航面板",
            [
                new("panel.thumbs", "缩略图", "\uE8A9", "切换到页面缩略图导航面板"),
                new("panel.outline", "目录大纲", "\uE8FD", "切换到文档目录大纲面板"),
                new("panel.bookmarks", "书签", "\uE728", "切换到文档书签面板"),
                new("panel.search", "搜索面板", "\uE721", "打开左侧全文搜索面板"),
            ]),
            new("阅读配色与模式",
            [
                new("reader.eyecare", "护眼纸色", "\uE790", "循环切换：原色 / 羊皮纸 / 豆沙绿"),
                new("reader.invert", "智能反色", "\uE793", "循环切换：原样 / 智能反色 / 完全反色"),
                new("reader.fullscreen", "全屏", "\uE740", "进入/退出全屏阅读 (F11)"),
                new("reader.presentation", "演示模式", "\uE786", "进入/退出全屏幻灯片演示 (F5)"),
                new("reader.speech", "语音朗读", "\uE767", "朗读当前页面正文"),
            ]),
        ]),
    ];
}
