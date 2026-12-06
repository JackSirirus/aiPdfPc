// SPDX-License-Identifier: AGPL-3.0-only
// Copyright (C) 2026 AIPDF contributors
using System.IO;
using System.Linq;
using AIPDF.Windows.Models;
using AIPDF.Windows.Tools;
using AIPDF.Windows.Views.Wizard;
using Xunit;

namespace AIPDF.Windows.Tests.Tools;

/// <summary>V8 新增 3 个办公高频 PDF 工具（insert_blank / header_footer / flatten）的 ViewModel 测试。</summary>
public sealed class V8NewToolsTests
{
    private static Tool LoadTool(string id) => ToolCatalog.Load().Single(t => t.Id == id);

    [Theory]
    [InlineData("1", false)]
    [InlineData("50", false)]
    [InlineData("0", true)]
    [InlineData("51", true)]
    [InlineData("abc", true)]
    public void InsertBlankViewModel_ValidatesCountRange(string countText, bool expectError)
    {
        var vm = new InsertBlankViewModel(bridge: null, LoadTool("insert_blank"))
        {
            OutputDir = Path.GetTempPath(),
            CountText = countText,
        };

        var error = ((IWizardToolAdapter)vm).ValidateParameters(["dummy.pdf"]);
        if (expectError)
        {
            Assert.False(string.IsNullOrWhiteSpace(error));
        }
        else
        {
            Assert.Null(error);
        }
    }

    [Fact]
    public void HeaderFooterViewModel_BuildsOptionsAndPrefillsPages()
    {
        var vm = new HeaderFooterViewModel(LoadTool("header_footer"), (_, _, _, _) => Task.CompletedTask);
        vm.PrefillPageRange(1, 3);
        vm.HeaderText = "内部资料";
        vm.Divider = true;

        var opts = vm.BuildOptions();
        Assert.Equal("1-3", opts["pages"]);
        Assert.Equal("内部资料", opts["headerText"]);
        Assert.Equal("true", opts["divider"]);
    }

    [Fact]
    public void FlattenViewModel_DefaultsBothFlagsTrue()
    {
        var vm = new FlattenViewModel(bridge: null, LoadTool("flatten"));

        Assert.True(vm.FlattenAnnots);
        Assert.True(vm.FlattenForms);
    }
}
