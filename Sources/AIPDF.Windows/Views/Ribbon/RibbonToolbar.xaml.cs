// SPDX-License-Identifier: AGPL-3.0-only
// Copyright (C) 2026 AIPDF contributors
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AIPDF.Windows.ViewModels;

namespace AIPDF.Windows.Views.Ribbon;

/// <summary>V7 Ribbon 分组工具栏视图：分类切换高亮 + 按钮动作上抛给宿主 MainWindow。</summary>
public partial class RibbonToolbar : UserControl
{
    public RibbonToolbar()
    {
        InitializeComponent();
        DataContext = new RibbonToolbarViewModel();
        Loaded += (_, _) => UpdateTabSelectionVisuals();
    }

    public RibbonToolbarViewModel ViewModel => (RibbonToolbarViewModel)DataContext;

    /// <summary>用户点击任一 Ribbon 按钮时触发，传递动作项给宿主路由。</summary>
    public event Action<RibbonActionItem>? ActionInvoked;

    private void OnTabClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: RibbonTabItem tab })
        {
            ViewModel.SelectTab(tab);
            UpdateTabSelectionVisuals();
        }
    }

    private void OnActionClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: RibbonActionItem action })
        {
            ActionInvoked?.Invoke(action);
        }
    }

    private void UpdateTabSelectionVisuals()
    {
        var selected = ViewModel.SelectedTab;
        for (var i = 0; i < TabStripItems.Items.Count; i++)
        {
            if (TabStripItems.ItemContainerGenerator.ContainerFromIndex(i) is DependencyObject container
                && FindVisualChild<Button>(container) is { } button
                && button.DataContext is RibbonTabItem tab)
            {
                button.Tag = ReferenceEquals(tab, selected) ? "Selected" : "Normal";
            }
        }
    }

    private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
    {
        var count = VisualTreeHelper.GetChildrenCount(parent);
        for (var i = 0; i < count; i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T match)
            {
                return match;
            }

            if (FindVisualChild<T>(child) is { } nested)
            {
                return nested;
            }
        }

        return null;
    }
}
