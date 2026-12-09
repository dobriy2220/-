using System.Windows;

namespace PharmacyApp;

public partial class ReceiptSettingsDialog : Window
{
    public ReceiptSettings Settings { get; private set; }

    public ReceiptSettingsDialog(ReceiptSettings settings)
    {
        InitializeComponent();
        LanguageService.ApplyWindow(this);
        Settings = new ReceiptSettings
        {
            ShopName = settings.ShopName,
            Address = settings.Address,
            Phone = settings.Phone,
            Footer = settings.Footer
        };
        ShopNameBox.Text = Settings.ShopName;
        AddressBox.Text = Settings.Address;
        PhoneBox.Text = Settings.Phone;
        FooterBox.Text = Settings.Footer;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        Settings.ShopName = ShopNameBox.Text.Trim();
        Settings.Address = AddressBox.Text.Trim();
        Settings.Phone = PhoneBox.Text.Trim();
        Settings.Footer = FooterBox.Text.Trim();
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
