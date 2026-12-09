using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace PharmacyApp;

public partial class ReceiptWindow : Window
{
    private readonly int _receiptNumber;
    private readonly ReceiptSettings _settings;
    private readonly DateTime _date;
    private readonly IReadOnlyList<ReceiptLine> _items;

    public ReceiptWindow(
        ReceiptSettings settings,
        int receiptNumber,
        DateTime date,
        IReadOnlyList<ReceiptLine> items)
    {
        InitializeComponent();
        LanguageService.ApplyWindow(this);
        _settings = settings;
        _receiptNumber = receiptNumber;
        _date = date;
        _items = items;
        ReceiptViewer.Document = CreateDocument();
    }

    private FlowDocument CreateDocument()
    {
        var document = new FlowDocument
        {
            FontFamily = new FontFamily("Consolas"),
            FontSize = 11,
            PageWidth = 227,
            PageHeight = 900,
            PagePadding = new Thickness(14),
            ColumnWidth = 199
        };

        AddParagraph(document, string.IsNullOrWhiteSpace(_settings.ShopName) ? "Дорухона" : _settings.ShopName,
            15, FontWeights.Bold, TextAlignment.Center);
        if (!string.IsNullOrWhiteSpace(_settings.Address))
            AddParagraph(document, _settings.Address, 10, FontWeights.Normal, TextAlignment.Center);
        if (!string.IsNullOrWhiteSpace(_settings.Phone))
            AddParagraph(document, _settings.Phone, 10, FontWeights.Normal, TextAlignment.Center);

        AddParagraph(document, "--------------------------------", 10, FontWeights.Normal, TextAlignment.Center);
        AddParagraph(document, LanguageService.Get("receipt.sale"), 12, FontWeights.Bold, TextAlignment.Center);
        AddParagraph(document, LanguageService.Format("receipt.number", _receiptNumber), 10, FontWeights.Normal, TextAlignment.Center);
        AddParagraph(document, _date.ToString("dd.MM.yyyy HH:mm:ss"), 10, FontWeights.Normal, TextAlignment.Center);
        AddParagraph(document, "--------------------------------", 10, FontWeights.Normal, TextAlignment.Center);

        foreach (var item in _items)
        {
            AddParagraph(document, item.MedicineName, 11, FontWeights.SemiBold, TextAlignment.Center);
            AddParagraph(
                document,
                $"{item.Quantity} x {LanguageService.FormatNumber(item.UnitPrice)} = {LanguageService.FormatMoney(item.LineTotal)}",
                10,
                FontWeights.Normal,
                TextAlignment.Center);
        }

        AddParagraph(document, "--------------------------------", 10, FontWeights.Normal, TextAlignment.Center);
        AddParagraph(
            document,
            $"{LanguageService.Get("receipt.total")}: {LanguageService.FormatMoney(_items.Sum(item => item.LineTotal))}",
            12,
            FontWeights.Bold,
            TextAlignment.Center);
        var defaultFooter = "Саломатии шумо - масъулияти мо!";
        var footer = string.Equals(_settings.Footer, defaultFooter, StringComparison.Ordinal)
            ? LanguageService.Get("receipt.footerDefault")
            : _settings.Footer;
        if (!string.IsNullOrWhiteSpace(footer))
            AddParagraph(document, footer, 10, FontWeights.Normal, TextAlignment.Center);

        return document;
    }

    private static void AddParagraph(
        FlowDocument document,
        string text,
        double fontSize,
        FontWeight fontWeight,
        TextAlignment alignment)
    {
        document.Blocks.Add(new Paragraph(new Run(text))
        {
            FontSize = fontSize,
            FontWeight = fontWeight,
            TextAlignment = alignment,
            Margin = new Thickness(0, 3, 0, 3)
        });
    }

    private void PrintReceipt_Click(object sender, RoutedEventArgs e)
    {
        var printDialog = new PrintDialog();
        if (printDialog.ShowDialog() != true) return;
        var paginator = ((IDocumentPaginatorSource)ReceiptViewer.Document).DocumentPaginator;
        printDialog.PrintDocument(paginator, $"Чек-{_receiptNumber}");
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}

public sealed class ReceiptLine
{
    public ReceiptLine(string medicineName, int quantity, decimal unitPrice)
    {
        MedicineName = medicineName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public string MedicineName { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }
    public decimal LineTotal => Quantity * UnitPrice;
}
