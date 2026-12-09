using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Text;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace PharmacyApp;

public partial class MainWindow : Window
{
    private readonly PharmacyStore _store;
    private readonly ObservableCollection<Medicine> _salesProducts = new();
    private readonly ObservableCollection<Medicine> _inventoryProducts = new();
    private readonly ObservableCollection<CartItem> _cartItems = new();
    private readonly ObservableCollection<Sale> _saleHistory = new();
    private readonly bool _isAdmin;
    private DateTime? _reportStartDate;
    private DateTime? _reportEndDate;

    public MainWindow(bool isAdmin = true, string displayName = "Мудири дорухона", string userCode = "st32514")
    {
        InitializeComponent();
        ApplyLanguage();
        _isAdmin = isAdmin;
        _store = PharmacyStore.Load();
        UserRoleText.Text = LanguageService.Get(isAdmin ? "role.admin" : "role.cashier");
        UserNameText.Text = displayName;
        UserCodeText.Text = userCode;
        NavInventory.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
        NavReports.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
        CashiersButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
        ResetPharmacyButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
        ReceiptSettingsButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
        SalesGrid.ItemsSource = _salesProducts;
        InventoryGrid.ItemsSource = _inventoryProducts;
        CartGrid.ItemsSource = _cartItems;
        SalesHistoryGrid.ItemsSource = _saleHistory;
        UpdateCartTotal();
        RefreshAll();
    }

    private void ApplyLanguage()
    {
        LanguageService.ApplyWindow(this);
        ApplyReportMenuLanguage();
        SetColumnHeaders(SalesGrid,
            "common.medicine", "common.category", "common.manufacturer", "common.price", "common.stock");
        SetColumnHeaders(CartGrid, "common.medicine", "common.quantity", "common.total");
        SetColumnHeaders(InventoryGrid,
            "common.sku", "common.medicine", "common.category", "common.manufacturer",
            "common.price", "common.stock", "inventory.lowStockLimit");
        SetColumnHeaders(SalesHistoryGrid,
            "common.time", "common.sku", "common.medicine", "common.quantity", "common.total");
    }

    private static void SetColumnHeaders(DataGrid grid, params string[] keys)
    {
        for (var index = 0; index < keys.Length && index < grid.Columns.Count; index++)
            grid.Columns[index].Header = LanguageService.Get(keys[index]);
    }

    private void ApplyReportMenuLanguage()
    {
        if (ReportButton.ContextMenu is not null)
        {
            foreach (var item in ReportButton.ContextMenu.Items.OfType<MenuItem>())
                if (item.Tag is string key && !string.IsNullOrWhiteSpace(key))
                    item.Header = LanguageService.Get(key);
        }
    }

    private void RefreshAll()
    {
        RefreshSales();
        RefreshInventory();
        RefreshReports();
    }

    private void RefreshSales()
    {
        _salesProducts.Clear();
        var term = SalesSearch.Text?.Trim() ?? "";
        foreach (var medicine in _store.Medicines
                     .Where(m => m.Quantity > 0 || !string.IsNullOrWhiteSpace(term))
                     .Where(m => string.IsNullOrWhiteSpace(term)
                         || m.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                         || m.Manufacturer.Contains(term, StringComparison.OrdinalIgnoreCase)
                         || m.Category.Contains(term, StringComparison.OrdinalIgnoreCase)
                         || m.Sku.Contains(term, StringComparison.OrdinalIgnoreCase))
                     .OrderByDescending(m => m.Quantity > 0))
            _salesProducts.Add(medicine);
    }

    private void RefreshInventory()
    {
        _inventoryProducts.Clear();
        var term = InventorySearch.Text?.Trim() ?? "";
        foreach (var medicine in _store.Medicines
                     .Where(m => string.IsNullOrWhiteSpace(term)
                         || m.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                         || m.Category.Contains(term, StringComparison.OrdinalIgnoreCase)
                         || m.Sku.Contains(term, StringComparison.OrdinalIgnoreCase)))
            _inventoryProducts.Add(medicine);
    }

    private void RefreshReports()
    {
        RefreshSalesHistory();

        var reportSales = _store.Sales.Where(s => IsInReportPeriod(s.Date)).ToList();
        TotalSalesText.Text = FormatMoney(reportSales.Sum(s => s.Total));
        var receiptCount = reportSales.Count(s => string.IsNullOrWhiteSpace(s.ReceiptId))
            + reportSales
                .Where(s => !string.IsNullOrWhiteSpace(s.ReceiptId))
                .Select(s => s.ReceiptId)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();
        SalesCountText.Text = receiptCount.ToString();
        LowStockText.Text = _store.Medicines.Count(m => m.Quantity <= m.MinQuantity).ToString();
    }

    private void RefreshSalesHistory()
    {
        _saleHistory.Clear();
        foreach (var sale in _store.Sales
                     .Where(s => IsInReportPeriod(s.Date))
                     .OrderByDescending(s => s.Date))
            _saleHistory.Add(sale);
    }

    private bool IsInReportPeriod(DateTime date)
    {
        if (_reportStartDate.HasValue && date.Date < _reportStartDate.Value.Date)
            return false;
        if (_reportEndDate.HasValue && date.Date > _reportEndDate.Value.Date)
            return false;
        return true;
    }

    private void SetReportPeriod(DateTime? startDate, DateTime? endDate, string periodKey)
    {
        _reportStartDate = startDate;
        _reportEndDate = endDate;
        ReportPeriodText.Text = string.IsNullOrWhiteSpace(periodKey)
            ? $"{startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}"
            : LanguageService.Get(periodKey);
        RefreshReports();
    }

    private void ReportButton_Click(object sender, RoutedEventArgs e)
    {
        ReportButton.ContextMenu?.SetValue(ContextMenu.PlacementTargetProperty, ReportButton);
        if (ReportButton.ContextMenu is not null)
            ReportButton.ContextMenu.IsOpen = true;
    }

    private void ReportToday_Click(object sender, RoutedEventArgs e)
    {
        var today = DateTime.Today;
        SetReportPeriod(today, today, "reports.today");
    }

    private void ReportWeek_Click(object sender, RoutedEventArgs e)
    {
        var today = DateTime.Today;
        SetReportPeriod(today.AddDays(-6), today, "reports.week");
    }

    private void ReportMonth_Click(object sender, RoutedEventArgs e)
    {
        var today = DateTime.Today;
        SetReportPeriod(new DateTime(today.Year, today.Month, 1), today, "reports.month");
    }

    private void ReportAll_Click(object sender, RoutedEventArgs e) =>
        SetReportPeriod(null, null, "reports.allDates");

    private void ReportCustom_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ReportPeriodDialog(
            _reportStartDate ?? DateTime.Today.AddDays(-6),
            _reportEndDate ?? DateTime.Today)
        {
            Owner = this
        };

        if (dialog.ShowDialog() == true)
        {
            var startDate = dialog.StartDate.Date;
            var endDate = dialog.EndDate.Date;
            if (endDate < startDate)
                (startDate, endDate) = (endDate, startDate);
            SetReportPeriod(startDate, endDate, "");
        }
    }

    private void DownloadReport_Click(object sender, RoutedEventArgs e)
    {
        var sales = _store.Sales
            .Where(s => IsInReportPeriod(s.Date))
            .OrderByDescending(s => s.Date)
            .ToList();

        var period = _reportStartDate.HasValue && _reportEndDate.HasValue
            ? $"{_reportStartDate.Value:dd.MM.yyyy} - {_reportEndDate.Value:dd.MM.yyyy}"
            : LanguageService.Get("reports.allDates");
        var dialog = new SaveFileDialog
        {
            Title = LanguageService.Get("reports.report"),
            Filter = "PDF (*.pdf)|*.pdf",
            FileName = $"sales-report-{DateTime.Now:yyyy-MM-dd-HHmm}.pdf",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
        };

        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            File.WriteAllBytes(dialog.FileName, CreatePdfReport(sales, period));
            MessageBox.Show(this, dialog.FileName, "PDF", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "PDF", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private byte[] CreatePdfReport(List<Sale> sales, string period)
    {
        const int rowsPerPage = 32;
        var pageCount = Math.Max(1, (sales.Count + rowsPerPage - 1) / rowsPerPage);
        var pdfObjects = new Dictionary<int, byte[]>();
        var kids = new List<string>();

        for (var pageIndex = 0; pageIndex < pageCount; pageIndex++)
        {
            var pageSales = sales
                .Skip(pageIndex * rowsPerPage)
                .Take(rowsPerPage)
                .ToList();
            var jpeg = RenderReportPage(pageSales, period, pageIndex + 1, pageCount);
            var pageObject = 3 + pageIndex * 3;
            var imageObject = pageObject + 1;
            var contentObject = pageObject + 2;
            kids.Add($"{pageObject} 0 R");

            pdfObjects[pageObject] = Encoding.ASCII.GetBytes(
                $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] " +
                $"/Resources << /XObject << /Im{pageIndex + 1} {imageObject} 0 R >> >> " +
                $"/Contents {contentObject} 0 R >>");
            pdfObjects[imageObject] = BuildJpegObject(jpeg);

            var content = Encoding.ASCII.GetBytes(
                $"q 595 0 0 842 0 0 cm /Im{pageIndex + 1} Do Q");
            pdfObjects[contentObject] = Encoding.ASCII.GetBytes(
                $"<< /Length {content.Length} >>\nstream\n")
                .Concat(content)
                .Concat(Encoding.ASCII.GetBytes("\nendstream"))
                .ToArray();
        }

        pdfObjects[1] = Encoding.ASCII.GetBytes("<< /Type /Catalog /Pages 2 0 R >>");
        pdfObjects[2] = Encoding.ASCII.GetBytes(
            $"<< /Type /Pages /Count {pageCount} /Kids [{string.Join(" ", kids)}] >>");

        var output = new MemoryStream();
        output.Write(Encoding.ASCII.GetBytes("%PDF-1.4\n"));
        var offsets = new int[pdfObjects.Count + 1];

        foreach (var id in Enumerable.Range(1, pdfObjects.Count).OrderBy(i => i))
        {
            offsets[id] = checked((int)output.Length);
            output.Write(Encoding.ASCII.GetBytes($"{id} 0 obj\n"));
            output.Write(pdfObjects[id]);
            output.Write(Encoding.ASCII.GetBytes("\nendobj\n"));
        }

        var xrefOffset = checked((int)output.Length);
        output.Write(Encoding.ASCII.GetBytes($"xref\n0 {pdfObjects.Count + 1}\n"));
        output.Write(Encoding.ASCII.GetBytes("0000000000 65535 f \n"));
        for (var id = 1; id <= pdfObjects.Count; id++)
            output.Write(Encoding.ASCII.GetBytes($"{offsets[id]:0000000000} 00000 n \n"));
        output.Write(Encoding.ASCII.GetBytes(
            $"trailer\n<< /Size {pdfObjects.Count + 1} /Root 1 0 R >>\n" +
            $"startxref\n{xrefOffset}\n%%EOF"));
        return output.ToArray();
    }

    private static byte[] BuildJpegObject(byte[] jpeg)
    {
        var header = Encoding.ASCII.GetBytes(
            $"<< /Type /XObject /Subtype /Image /Width 794 /Height 1123 " +
            $"/ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {jpeg.Length} >>\nstream\n");
        return header
            .Concat(jpeg)
            .Concat(Encoding.ASCII.GetBytes("\nendstream"))
            .ToArray();
    }

    private byte[] RenderReportPage(List<Sale> sales, string period, int pageNumber, int pageCount)
    {
        const double width = 794;
        const double height = 1123;
        var visual = new DrawingVisual();
        using (var context = visual.RenderOpen())
        {
            context.DrawRectangle(Brushes.White, null, new Rect(0, 0, width, height));
            context.DrawRectangle(new SolidColorBrush(Color.FromRgb(31, 143, 112)), null, new Rect(0, 0, width, 150));

            DrawPdfText(context, _store.Settings.ShopName, 60, 48, 34, Brushes.White, FontWeights.Bold);
            DrawPdfText(context, LanguageService.Get("page.reports"), 60, 100, 24, Brushes.White, FontWeights.SemiBold);

            DrawPdfText(context, period, 60, 180, 18, Brushes.DarkSlateGray, FontWeights.Bold);
            DrawPdfText(context,
                $"{LanguageService.Get("reports.totalSales")}: {_store.Sales.Where(s => IsInReportPeriod(s.Date)).Sum(s => s.Total):N2} " +
                LanguageService.Get("common.currency"),
                60, 220, 17, new SolidColorBrush(Color.FromRgb(31, 143, 112)), FontWeights.Bold);
            DrawPdfText(context,
                $"{LanguageService.Get("reports.salesCount")}: {sales.Count}",
                470, 220, 17, Brushes.DarkSlateGray, FontWeights.Bold);

            var headerY = 270;
            context.DrawRectangle(new SolidColorBrush(Color.FromRgb(232, 240, 238)), null, new Rect(50, headerY - 15, 694, 48));
            DrawPdfText(context, LanguageService.Get("common.time"), 60, headerY, 14, Brushes.DarkSlateGray, FontWeights.Bold);
            DrawPdfText(context, "SKU", 220, headerY, 14, Brushes.DarkSlateGray, FontWeights.Bold);
            DrawPdfText(context, LanguageService.Get("common.medicine"), 320, headerY, 14, Brushes.DarkSlateGray, FontWeights.Bold);
            DrawPdfText(context, LanguageService.Get("common.quantity"), 650, headerY, 14, Brushes.DarkSlateGray, FontWeights.Bold);
            DrawPdfText(context, LanguageService.Get("common.total"), 710, headerY, 14, Brushes.DarkSlateGray, FontWeights.Bold);

            var y = headerY + 55;
            foreach (var sale in sales)
            {
                context.DrawLine(new Pen(Brushes.LightGray, 1), new Point(50, y - 12), new Point(744, y - 12));
                DrawPdfText(context, sale.DateDisplay, 60, y, 12, Brushes.DimGray, FontWeights.Normal);
                DrawPdfText(context, sale.Sku, 220, y, 12, Brushes.DimGray, FontWeights.Normal);
                DrawPdfText(context, sale.MedicineName.Length > 28 ? sale.MedicineName[..28] + "..." : sale.MedicineName,
                    320, y, 12, Brushes.DimGray, FontWeights.Normal);
                DrawPdfText(context, sale.Quantity.ToString(), 650, y, 12, Brushes.DimGray, FontWeights.Normal);
                DrawPdfText(context, sale.TotalDisplay, 710, y, 12, Brushes.DimGray, FontWeights.Normal);
                y += 25;
            }

            DrawPdfText(context,
                $"{pageNumber} / {pageCount}",
                700, 1080, 12, Brushes.Gray, FontWeights.Normal);
        }

        var bitmap = new RenderTargetBitmap((int)width, (int)height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var encoder = new JpegBitmapEncoder { QualityLevel = 90 };
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = new MemoryStream();
        encoder.Save(stream);
        return stream.ToArray();
    }

    private static void DrawPdfText(DrawingContext context, string text, double x, double y,
        double size, Brush foreground, FontWeight weight)
    {
        var formatted = new FormattedText(
            text,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            new Typeface(new FontFamily("Tahoma"), FontStyles.Normal, weight, FontStretches.Normal),
            size,
            foreground,
            1);
        context.DrawText(formatted, new Point(x, y));
    }

    private void SetNav(Button active)
    {
        var buttons = new[] { NavSales, NavInventory, NavReports };
        foreach (var button in buttons)
        {
            button.Background = Brushes.Transparent;
            button.Foreground = (SolidColorBrush)new BrushConverter().ConvertFrom("#D8E8E4")!;
        }
        active.Background = (SolidColorBrush)new BrushConverter().ConvertFrom("#2DB58B")!;
        active.Foreground = Brushes.White;
    }

    private void NavSales_Click(object sender, RoutedEventArgs e)
    {
        SetNav(NavSales);
        SalesPage.Visibility = Visibility.Visible;
        InventoryPage.Visibility = Visibility.Collapsed;
        ReportsPage.Visibility = Visibility.Collapsed;
        PageTitle.Text = LanguageService.Get("page.sales");
    }

    private void NavInventory_Click(object sender, RoutedEventArgs e)
    {
        SetNav(NavInventory);
        SalesPage.Visibility = Visibility.Collapsed;
        InventoryPage.Visibility = Visibility.Visible;
        ReportsPage.Visibility = Visibility.Collapsed;
        PageTitle.Text = LanguageService.Get("page.inventory");
    }

    private void NavReports_Click(object sender, RoutedEventArgs e)
    {
        SetNav(NavReports);
        SalesPage.Visibility = Visibility.Collapsed;
        InventoryPage.Visibility = Visibility.Collapsed;
        ReportsPage.Visibility = Visibility.Visible;
        PageTitle.Text = LanguageService.Get("page.reports");
        RefreshReports();
    }

    private void ResetPharmacy_Click(object sender, RoutedEventArgs e)
    {
        if (!_isAdmin) return;

        var confirmation = MessageBox.Show(
            this,
            LanguageService.Get("reports.resetConfirm"),
            LanguageService.Get("reports.resetTitle"),
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No);
        if (confirmation != MessageBoxResult.Yes) return;

        _store.Sales.Clear();
        foreach (var medicine in _store.Medicines)
            medicine.Quantity = 0;
        _cartItems.Clear();
        _store.Save();
        UpdateCartTotal();
        RefreshAll();
        SelectedName.Text = LanguageService.Get("sales.selectMedicine");
        SelectedDetails.Text = "—";
        SaleMessage.Text = "";
    }

    private void SalesSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        SalesSearchHint.Visibility = string.IsNullOrWhiteSpace(SalesSearch.Text)
            ? Visibility.Visible
            : Visibility.Collapsed;
        RefreshSales();
    }

    private void InventorySearch_TextChanged(object sender, TextChangedEventArgs e) => RefreshInventory();

    private void SalesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (SalesGrid.SelectedItem is not Medicine medicine) return;
        SelectedName.Text = medicine.Name;
        SelectedDetails.Text = LanguageService.Format("sales.details", medicine.Sku, medicine.Price, medicine.Quantity);
        SaleQuantity.Text = "1";
        SaleMessage.Foreground = (SolidColorBrush)new BrushConverter().ConvertFrom("#C0392B")!;
        SaleMessage.Text = medicine.Quantity > 0
            ? ""
            : LanguageService.Get("sales.emptyStock");
    }

    private void AddToCart_Click(object sender, RoutedEventArgs e)
    {
        if (SalesGrid.SelectedItem is not Medicine medicine)
        {
            ShowSaleMessage(LanguageService.Get("sales.selectFirst"));
            return;
        }
        if (!int.TryParse(SaleQuantity.Text, out var quantity) || quantity <= 0)
        {
            ShowSaleMessage(LanguageService.Get("sales.invalidQuantity"));
            return;
        }

        var cartIndex = -1;
        for (var index = 0; index < _cartItems.Count; index++)
        {
            if (string.Equals(_cartItems[index].Medicine.Sku, medicine.Sku, StringComparison.OrdinalIgnoreCase))
            {
                cartIndex = index;
                break;
            }
        }

        var quantityInCart = cartIndex >= 0 ? _cartItems[cartIndex].Quantity : 0;
        if (medicine.Quantity <= 0 || quantity > medicine.Quantity - quantityInCart)
        {
            ShowSaleMessage(LanguageService.Format(
                "sales.insufficientStock",
                Math.Max(0, medicine.Quantity - quantityInCart)));
            return;
        }

        var updatedQuantity = quantityInCart + quantity;
        if (cartIndex >= 0)
            _cartItems[cartIndex] = new CartItem(medicine, updatedQuantity);
        else
            _cartItems.Add(new CartItem(medicine, updatedQuantity));

        UpdateCartTotal();
        SaleQuantity.Text = "1";
        SaleMessage.Foreground = (SolidColorBrush)new BrushConverter().ConvertFrom("#1F8F70")!;
        SaleMessage.Text = LanguageService.Get("sales.added");
    }

    private void RemoveCartItem_Click(object sender, RoutedEventArgs e)
    {
        if (CartGrid.SelectedItem is not CartItem item)
        {
            ShowSaleMessage(LanguageService.Get("sales.removeSelect"));
            return;
        }

        _cartItems.Remove(item);
        UpdateCartTotal();
        SaleMessage.Text = "";
    }

    private void UpdateCartTotal()
    {
        SaleTotal.Text = FormatMoney(_cartItems.Sum(item => item.Medicine.Price * item.Quantity));
    }

    private void ShowSaleMessage(string message)
    {
        SaleMessage.Foreground = (SolidColorBrush)new BrushConverter().ConvertFrom("#C0392B")!;
        SaleMessage.Text = message;
    }

    private static string FormatMoney(decimal amount) => LanguageService.FormatMoney(amount);

    private void ConfirmSale_Click(object sender, RoutedEventArgs e)
    {
        if (_cartItems.Count == 0)
        {
            ShowSaleMessage(LanguageService.Get("sales.emptyCart"));
            return;
        }

        var unavailableItem = _cartItems.FirstOrDefault(item => item.Quantity > item.Medicine.Quantity);
        if (unavailableItem is not null)
        {
            ShowSaleMessage(LanguageService.Format("sales.cartStockChanged", unavailableItem.Medicine.Name));
            return;
        }

        var date = DateTime.Now;
        var receiptId = Guid.NewGuid().ToString("N");
        var receiptNumber = _store.Sales
            .Select(sale => sale.ReceiptNumber)
            .DefaultIfEmpty(0)
            .Max() + 1;
        var receiptLines = _cartItems
            .Select(item => new ReceiptLine(item.Medicine.Name, item.Quantity, item.Medicine.Price))
            .ToArray();
        foreach (var item in _cartItems)
        {
            item.Medicine.Quantity -= item.Quantity;
            _store.Sales.Add(new Sale
            {
                ReceiptId = receiptId,
                ReceiptNumber = receiptNumber,
                Date = date,
                Sku = item.Medicine.Sku,
                MedicineName = item.Medicine.Name,
                Quantity = item.Quantity,
                Total = item.Medicine.Price * item.Quantity
            });
        }

        _store.Save();
        _cartItems.Clear();
        UpdateCartTotal();
        RefreshAll();
        SalesGrid.SelectedItem = null;
        SelectedName.Text = LanguageService.Get("sales.selectMedicine");
        SelectedDetails.Text = "—";
        SaleQuantity.Text = "1";
        SaleMessage.Foreground = (SolidColorBrush)new BrushConverter().ConvertFrom("#1F8F70")!;
        SaleMessage.Text = LanguageService.Get("sales.success");

        var receipt = new ReceiptWindow(_store.Settings, receiptNumber, date, receiptLines)
        {
            Owner = this
        };
        receipt.ShowDialog();
    }

    private void ReceiptSettings_Click(object sender, RoutedEventArgs e)
    {
        if (!_isAdmin) return;

        var dialog = new ReceiptSettingsDialog(_store.Settings);
        dialog.Owner = this;
        if (dialog.ShowDialog() == true)
        {
            _store.Settings = dialog.Settings;
            _store.Save();
        }
    }

    private void Cashiers_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new CashierManagementDialog(_store);
        dialog.Owner = this;
        dialog.ShowDialog();
        _store.Save();
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        var login = new LoginWindow();
        login.Show();
        Close();
    }

    private void AddMedicine_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new MedicineDialog();
        dialog.Owner = this;
        if (dialog.ShowDialog() != true) return;

        _store.Medicines.Add(dialog.Medicine);
        _store.Save();
        RefreshAll();
    }

    private void EditMedicine_Click(object sender, RoutedEventArgs e)
    {
        if (InventoryGrid.SelectedItem is not Medicine medicine)
        {
            MessageBox.Show(this, LanguageService.Get("medicine.selectToEdit"),
                LanguageService.Get("medicine.editTitle"), MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var dialog = new MedicineDialog(medicine) { Owner = this };
        if (dialog.ShowDialog() != true) return;

        medicine.Name = dialog.Medicine.Name;
        medicine.Manufacturer = dialog.Medicine.Manufacturer;
        medicine.Price = dialog.Medicine.Price;
        medicine.Quantity = dialog.Medicine.Quantity;
        medicine.MinQuantity = dialog.Medicine.MinQuantity;
        medicine.Category = dialog.Medicine.Category;

        for (var index = 0; index < _cartItems.Count; index++)
        {
            if (ReferenceEquals(_cartItems[index].Medicine, medicine))
                _cartItems[index] = new CartItem(medicine, _cartItems[index].Quantity);
        }

        _store.Save();
        RefreshAll();
        UpdateCartTotal();
    }
}

public class Medicine
{
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int MinQuantity { get; set; } = 5;
    public string PriceDisplay => LanguageService.FormatMoney(Price);
}

public class Sale
{
    public string ReceiptId { get; set; } = "";
    public int ReceiptNumber { get; set; }
    public DateTime Date { get; set; }
    public string Sku { get; set; } = "";
    public string MedicineName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Total { get; set; }
    public string DateDisplay => Date.ToString("dd.MM.yyyy HH:mm");
    public string TotalDisplay => LanguageService.FormatMoney(Total);
}

public sealed class CartItem
{
    public CartItem(Medicine medicine, int quantity)
    {
        Medicine = medicine;
        Quantity = quantity;
    }

    public Medicine Medicine { get; }
    public int Quantity { get; }
    public string Name => Medicine.Name;
    public string LineTotalDisplay => LanguageService.FormatMoney(Medicine.Price * Quantity);
}

public class PharmacyStore
{
    public List<Medicine> Medicines { get; set; } = new();
    public List<Sale> Sales { get; set; } = new();
    public List<CashierAccount> Cashiers { get; set; } = new();
    public ReceiptSettings Settings { get; set; } = new();

    private static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Dorugahon");
    private static readonly string FilePath = Path.Combine(Folder, "pharmacy.json");

    public static PharmacyStore Load()
    {
        var exists = File.Exists(FilePath);
        var store = exists
            ? JsonSerializer.Deserialize<PharmacyStore>(File.ReadAllText(FilePath))
                ?? throw new InvalidDataException("The saved pharmacy data is empty or invalid.")
            : Seed();

        store.Medicines ??= new List<Medicine>();
        store.Sales ??= new List<Sale>();
        store.Cashiers ??= new List<CashierAccount>();
        store.Settings ??= new ReceiptSettings();

        var catalogPath = Path.Combine(AppContext.BaseDirectory, "medicine-catalog.json");
        using var catalogStream = File.OpenRead(catalogPath);
        var catalog = JsonSerializer.Deserialize<MedicineCatalogData>(catalogStream)
            ?? throw new InvalidDataException("The bundled medicine catalog is empty or invalid.");
        if (catalog.Products.Count == 0)
            throw new InvalidDataException("The bundled medicine catalog contains no products.");

        var knownSkus = store.Medicines
            .Select(m => m.Sku)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var imported = false;
        foreach (var product in catalog.Products)
        {
            if (string.IsNullOrWhiteSpace(product.Sku) ||
                string.IsNullOrWhiteSpace(product.Name) ||
                string.IsNullOrWhiteSpace(product.Category) ||
                product.Price < 0)
                throw new InvalidDataException("The bundled medicine catalog contains an invalid product.");

            if (!knownSkus.Add(product.Sku)) continue;
            store.Medicines.Add(new Medicine
            {
                Sku = product.Sku,
                Name = product.Name,
                Category = product.Category,
                Price = product.Price,
                Quantity = 0,
                MinQuantity = 5
            });
            imported = true;
        }

        var receiptNumbersChanged = store.AssignReceiptNumbers();
        if (imported || receiptNumbersChanged || !exists) store.Save();
        return store;
    }

    private bool AssignReceiptNumbers()
    {
        var usedNumbers = new HashSet<int>();
        var changed = false;
        var receipts = Sales
            .Select((sale, index) => new
            {
                Sale = sale,
                Key = string.IsNullOrWhiteSpace(sale.ReceiptId)
                    ? $"legacy-{index}"
                    : $"receipt-{sale.ReceiptId}"
            })
            .GroupBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
            .OrderBy(group => group.Min(item => item.Sale.Date))
            .ThenBy(group => group.Key, StringComparer.OrdinalIgnoreCase);

        foreach (var receipt in receipts)
        {
            var number = receipt
                .Select(item => item.Sale.ReceiptNumber)
                .Where(value => value > 0)
                .Distinct()
                .OrderBy(value => value)
                .FirstOrDefault();
            if (number == 0 || usedNumbers.Contains(number))
            {
                number = 1;
                while (usedNumbers.Contains(number)) number++;
            }

            foreach (var item in receipt)
            {
                if (item.Sale.ReceiptNumber == number) continue;
                item.Sale.ReceiptNumber = number;
                changed = true;
            }
            usedNumbers.Add(number);
        }

        return changed;
    }

    public void Save()
    {
        Directory.CreateDirectory(Folder);
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FilePath, json);
    }

    private static PharmacyStore Seed()
    {
        return new PharmacyStore
        {
            Medicines = new List<Medicine>
            {
                new() { Sku = "MED-001", Name = "Парацетамол 500 мг", Manufacturer = "Dushanbe Pharma", Price = 4.50m, Quantity = 120, MinQuantity = 20 },
                new() { Sku = "MED-002", Name = "Амоксициллин 250 мг", Manufacturer = "MedLine", Price = 18.20m, Quantity = 45, MinQuantity = 10 },
                new() { Sku = "MED-003", Name = "Аскорбин 100 мг", Manufacturer = "Vitamins Plus", Price = 6.80m, Quantity = 8, MinQuantity = 15 },
                new() { Sku = "MED-004", Name = "Ибупрофен 400 мг", Manufacturer = "HealthLab", Price = 12.30m, Quantity = 72, MinQuantity = 15 },
                new() { Sku = "MED-005", Name = "Ситрамон", Manufacturer = "TajPharm", Price = 5.10m, Quantity = 4, MinQuantity = 10 }
            }
        };
    }
}

public sealed class MedicineCatalogData
{
    public string Source { get; set; } = "";
    public string CapturedAt { get; set; } = "";
    public List<MedicineCatalogProduct> Products { get; set; } = new();
}

public sealed class MedicineCatalogProduct
{
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
}
