using System.Globalization;
using System.Windows;

namespace PharmacyApp;

public partial class MedicineDialog : Window
{
    private readonly Medicine? _existingMedicine;

    public Medicine Medicine { get; private set; } = new();

    public MedicineDialog(Medicine? medicine = null)
    {
        InitializeComponent();
        LanguageService.ApplyWindow(this);
        _existingMedicine = medicine;
        if (_existingMedicine is null) return;

        Title = LanguageService.Get("medicine.editTitle");
        DialogTitle.Text = LanguageService.Get("medicine.editDetails");
        SkuBox.Text = _existingMedicine.Sku;
        SkuBox.IsReadOnly = true;
        NameBox.Text = _existingMedicine.Name;
        ManufacturerBox.Text = _existingMedicine.Manufacturer;
        PriceBox.Text = _existingMedicine.Price.ToString(CultureInfo.CurrentCulture);
        QuantityBox.Text = _existingMedicine.Quantity.ToString();
        MinQuantityBox.Text = _existingMedicine.MinQuantity.ToString();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(SkuBox.Text) ||
            string.IsNullOrWhiteSpace(NameBox.Text))
        {
            ErrorText.Text = LanguageService.Get("medicine.skuRequired");
            return;
        }
        if (!decimal.TryParse(PriceBox.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var price) || price < 0)
        {
            ErrorText.Text = LanguageService.Get("medicine.invalidPrice");
            return;
        }
        if (!int.TryParse(QuantityBox.Text, out var quantity) || quantity < 0)
        {
            ErrorText.Text = LanguageService.Get("medicine.invalidQuantity");
            return;
        }
        if (!int.TryParse(MinQuantityBox.Text, out var minQuantity) || minQuantity < 0)
        {
            ErrorText.Text = LanguageService.Get("medicine.invalidThreshold");
            return;
        }

        Medicine = new Medicine
        {
            Sku = SkuBox.Text.Trim(),
            Name = NameBox.Text.Trim(),
            Manufacturer = ManufacturerBox.Text.Trim(),
            Category = _existingMedicine?.Category ?? "",
            Price = price,
            Quantity = quantity,
            MinQuantity = minQuantity
        };
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
