// SPDX-License-Identifier: AGPL-3.0-only
// Copyright (C) 2026 AIPDF contributors
using System.Linq;
using AIPDF.Windows.Models;
using AIPDF.Windows.Tools;
using Xunit;

namespace AIPDF.Windows.Tests.Tools;

/// <summary>V5 新增 3 个开源 PDF 工具（nup / resize_pages / pdf_to_long_image）的 ViewModel 与参数测试。</summary>
public sealed class V5NewToolsTests
{
    private static Tool LoadTool(string id) => ToolCatalog.Load().Single(t => t.Id == id);

    [Fact]
    public void NupViewModel_LoadsCatalogDefaults()
    {
        var vm = new NupViewModel(bridge: null, LoadTool("nup"));

        Assert.Equal("2up", vm.Layout);
        Assert.Equal("a4", vm.Paper);
        Assert.Equal("auto", vm.Orientation);
        Assert.Equal("none", vm.Border);
        Assert.Contains("9up", vm.LayoutChoices);
    }

    [Fact]
    public void ResizePagesViewModel_BuildsOptionsAndPrefillsPages()
    {
        var vm = new ResizePagesViewModel(LoadTool("resize_pages"), (_, _, _, _) => Task.CompletedTask);
        vm.PrefillPageRange(2, 5);
        vm.PageSize = "letter";
        vm.Orientation = "portrait";

        var opts = vm.BuildOptions();
        Assert.Equal("2-5", opts["pages"]);
        Assert.Equal("letter", opts["pageSize"]);
        Assert.Equal("portrait", opts["orientation"]);
    }

    [Theory]
    [InlineData("0", false)]
    [InlineData("12", false)]
    [InlineData("200", false)]
    [InlineData("-1", true)]
    [InlineData("201", true)]
    [InlineData("abc", true)]
    public void PdfToLongImageViewModel_ValidatesGapRange(string gapText, bool expectError)
    {
        var vm = new PdfToLongImageViewModel(bridge: null, LoadTool("pdf_to_long_image"))
        {
            OutputDir = System.IO.Path.GetTempPath(),
        };
        vm.GapText = gapText;

        var error = ((Views.Wizard.IWizardToolAdapter)vm).ValidateParameters(["dummy.pdf"]);
        if (expectError)
        {
            Assert.False(string.IsNullOrWhiteSpace(error));
        }
        else
        {
            Assert.Null(error);
        }
    }
}
