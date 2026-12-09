using System.Windows;
using System.Windows.Input;

namespace PharmacyApp;

public partial class LoginWindow : Window
{
    private const string AdminCode = "st32514";
    private const string AdminPassword = "st32513";

    public LoginWindow()
    {
        LanguageService.Load();
        InitializeComponent();
        LanguageComboBox.SelectedValue = LanguageService.CurrentCode;
        LanguageComboBox.SelectionChanged += LanguageComboBox_SelectionChanged;
        ApplyLanguage();
        UserCodeBox.Text = AdminCode;
        PasswordBox.Focus();
        UserCodeBox.KeyDown += LoginField_KeyDown;
        PasswordBox.KeyDown += LoginField_KeyDown;
    }

    private void ApplyLanguage()
    {
        LanguageService.ApplyWindow(this);
        UserCodeBox.ToolTip = LanguageService.Get("login.codeTip");
        PasswordBox.ToolTip = LanguageService.Get("login.passwordTip");
    }

    private void LanguageComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (LanguageComboBox.SelectedValue is not string code ||
            string.Equals(code, LanguageService.CurrentCode, StringComparison.Ordinal))
            return;

        LanguageService.Set(code);
        ApplyLanguage();
    }

    private void LoginField_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            Login_Click(this, new RoutedEventArgs());
            e.Handled = true;
        }
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        var store = PharmacyStore.Load();
        if (string.Equals(UserCodeBox.Text.Trim(), AdminCode, StringComparison.OrdinalIgnoreCase) &&
            PasswordBox.Password == AdminPassword)
        {
            var mainWindow = new MainWindow(true, LanguageService.Get("role.managerName"), AdminCode);
            mainWindow.Show();
            Close();
            return;
        }

        var cashier = store.Cashiers.FirstOrDefault(c =>
            c.IsActive &&
            string.Equals(c.Code, UserCodeBox.Text.Trim(), StringComparison.OrdinalIgnoreCase) &&
            c.Password == PasswordBox.Password);
        if (cashier != null)
        {
            var mainWindow = new MainWindow(false, cashier.Name, cashier.Code);
            mainWindow.Show();
            Close();
            return;
        }

        ErrorText.Text = LanguageService.Get("login.badCredentials");
        PasswordBox.Clear();
        PasswordBox.Focus();
    }
}
