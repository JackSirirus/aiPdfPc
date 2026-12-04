// SPDX-License-Identifier: AGPL-3.0-only
// Copyright (C) 2026 AIPDF contributors
using System.Windows.Media;
using AIPDF.Windows.Services;
using AIPDF.Windows.ViewModels;
using Xunit;

namespace AIPDF.Windows.Tests.Reader;

/// <summary>V6 体验追平测试：手形平移模式（H）、护眼阅读纸色循环、快捷键友好展示。</summary>
public sealed class V6ReaderExperienceTests
{
    [Fact]
    public void ToggleHandTool_FlipsStateAndLabel()
    {
        var vm = new ReaderViewModel(renderService: null);

        Assert.False(vm.IsHandToolActive);
        Assert.Equal("选择", vm.HandToolLabel);

        vm.ToggleHandToolCommand.Execute(null);
        Assert.True(vm.IsHandToolActive);
        Assert.Equal("手形", vm.HandToolLabel);

        vm.ToggleHandToolCommand.Execute(null);
        Assert.False(vm.IsHandToolActive);
        Assert.Equal("选择", vm.HandToolLabel);
    }

    [Fact]
    public void CycleEyeCareTint_CyclesOffSepiaGreenOff_WithFrozenBrushes()
    {
        var vm = new ReaderViewModel(renderService: null);

        Assert.Equal(0, vm.EyeCareTintMode);
        Assert.Equal("护眼", vm.EyeCareTintLabel);
        Assert.Equal(Brushes.Transparent, vm.EyeCareOverlayBrush);

        vm.CycleEyeCareTintCommand.Execute(null);
        Assert.Equal(1, vm.EyeCareTintMode);
        Assert.Equal("羊皮纸", vm.EyeCareTintLabel);
        Assert.NotEqual(Brushes.Transparent, vm.EyeCareOverlayBrush);
        Assert.True(vm.EyeCareOverlayBrush.IsFrozen);

        vm.CycleEyeCareTintCommand.Execute(null);
        Assert.Equal(2, vm.EyeCareTintMode);
        Assert.Equal("豆沙绿", vm.EyeCareTintLabel);
        Assert.True(vm.EyeCareOverlayBrush.IsFrozen);

        vm.CycleEyeCareTintCommand.Execute(null);
        Assert.Equal(0, vm.EyeCareTintMode);
        Assert.Equal("护眼", vm.EyeCareTintLabel);
        Assert.Equal(Brushes.Transparent, vm.EyeCareOverlayBrush);
    }

    [Fact]
    public void ShortcutSettingItem_ExposesHumanFriendlyDisplayGesture()
    {
        var action = ShortcutRegistry.Actions.Single(a => a.Id == ShortcutRegistry.OpenSettings);
        var item = new ShortcutSettingItem(action);

        Assert.Equal("Ctrl+OemComma", item.Gesture);
        Assert.Equal("Ctrl+,", item.DisplayGesture);
    }
}
