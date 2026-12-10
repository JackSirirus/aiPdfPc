// SPDX-License-Identifier: AGPL-3.0-only
// Copyright (C) 2026 AIPDF contributors
using System;
using System.Linq;
using AIPDF.Windows.Models;
using AIPDF.Windows.ViewModels;
using Xunit;

namespace AIPDF.Windows.Tests.ViewModels;

/// <summary>V7 Ribbon 分组工具栏视图模型测试：7 大分类、工具 Id 真源一致性、折叠/展开状态机。</summary>
public sealed class RibbonToolbarViewModelTests
{
    [Fact]
    public void Tabs_ContainAllSevenOfficeCategories_WithNonEmptyGroupsAndActions()
    {
        var vm = new RibbonToolbarViewModel();

        Assert.Equal(7, vm.Tabs.Count);
        Assert.Equal(["开始", "批注", "页面", "编辑", "转换", "保护", "视图"], vm.Tabs.Select(t => t.Title).ToArray());
        Assert.Equal(vm.Tabs[0], vm.SelectedTab);

        Assert.All(vm.Tabs, tab =>
        {
            Assert.NotEmpty(tab.Groups);
            Assert.All(tab.Groups, group =>
            {
                Assert.NotEmpty(group.Actions);
                Assert.All(group.Actions, action =>
                {
                    Assert.False(string.IsNullOrWhiteSpace(action.ActionId));
                    Assert.False(string.IsNullOrWhiteSpace(action.Label));
                    Assert.False(string.IsNullOrWhiteSpace(action.Glyph));
                    Assert.False(string.IsNullOrWhiteSpace(action.ToolTip));
                });
            });
        });
    }

    [Fact]
    public void AllToolActions_MatchRegisteredCatalogToolIds()
    {
        var catalogIds = ToolCatalog.Load().Select(t => t.Id).ToHashSet(StringComparer.Ordinal);
        var vm = new RibbonToolbarViewModel();
        var toolActions = vm.Tabs
            .SelectMany(t => t.Groups)
            .SelectMany(g => g.Actions)
            .Where(a => a.ToolId is not null)
            .ToList();

        Assert.NotEmpty(toolActions);
        Assert.All(toolActions, action => Assert.Contains(action.ToolId!, catalogIds));
    }

    [Fact]
    public void ToggleCollapse_AndSelectTab_AutoExpandsWhenCollapsed()
    {
        var vm = new RibbonToolbarViewModel();

        Assert.False(vm.IsCollapsed);
        vm.ToggleCollapseCommand.Execute(null);
        Assert.True(vm.IsCollapsed);

        // 收起态下点击任意分类 Tab 必须自动展开工具带
        vm.SelectTabCommand.Execute(vm.Tabs[2]);
        Assert.Equal(vm.Tabs[2], vm.SelectedTab);
        Assert.False(vm.IsCollapsed);
    }

    [Fact]
    public void AnnotateTab_ExposesAllSixDirectDrawToolActions()
    {
        var vm = new RibbonToolbarViewModel();
        var annotateTab = Assert.Single(vm.Tabs, t => t.Id == "annotate");
        var actionIds = annotateTab.Groups
            .SelectMany(g => g.Actions)
            .Select(a => a.ActionId)
            .ToHashSet(StringComparer.Ordinal);

        foreach (var expected in new[]
        {
            "reader.draw.ink",
            "reader.draw.square",
            "reader.draw.circle",
            "reader.draw.line",
            "reader.draw.arrow",
            "reader.draw.stamp",
        })
        {
            Assert.Contains(expected, actionIds);
        }
    }
}
