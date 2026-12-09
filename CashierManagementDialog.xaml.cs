using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace PharmacyApp;

public partial class CashierManagementDialog : Window
{
    private readonly PharmacyStore _store;
    private readonly ObservableCollection<CashierAccount> _cashiers = new();

    public CashierManagementDialog(PharmacyStore store)
    {
        InitializeComponent();
        LanguageService.ApplyWindow(this);
        CashiersGrid.Columns[0].Header = LanguageService.Get("cashier.name");
        CashiersGrid.Columns[1].Header = LanguageService.Get("cashier.loginCode");
        CashiersGrid.Columns[2].Header = LanguageService.Get("cashier.active");
        _store = store;
        CashiersGrid.ItemsSource = _cashiers;
        Refresh();
    }

    private void Refresh()
    {
        _cashiers.Clear();
        foreach (var cashier in _store.Cashiers)
            _cashiers.Add(cashier);
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var name = NameBox.Text.Trim();
        var code = CodeBox.Text.Trim();
        var password = PasswordBox.Text.Trim();

        if (name.Length == 0 || code.Length == 0 || password.Length < 4)
        {
            ErrorText.Text = LanguageService.Get("cashier.invalid");
            return;
        }
        if (_store.Cashiers.Any(c => c.Code.Equals(code, StringComparison.OrdinalIgnoreCase)))
        {
            ErrorText.Text = LanguageService.Get("cashier.duplicate");
            return;
        }

        _store.Cashiers.Add(new CashierAccount
        {
            Name = name,
            Code = code,
            Password = password,
            IsActive = true
        });
        NameBox.Clear();
        CodeBox.Clear();
        PasswordBox.Clear();
        ErrorText.Text = "";
        Refresh();
    }

    private void Toggle_Click(object sender, RoutedEventArgs e)
    {
        if (CashiersGrid.SelectedItem is not CashierAccount cashier)
            return;
        cashier.IsActive = !cashier.IsActive;
        CashiersGrid.Items.Refresh();
    }
}
