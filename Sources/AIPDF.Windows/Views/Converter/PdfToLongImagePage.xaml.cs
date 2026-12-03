// SPDX-License-Identifier: AGPL-3.0-only
// Copyright (C) 2026 AIPDF contributors
using System.Windows.Controls;
using AIPDF.Windows.Tools;

namespace AIPDF.Windows.Views.Converter;

public partial class PdfToLongImagePage : UserControl
{
    public PdfToLongImagePage(PdfToLongImageViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
