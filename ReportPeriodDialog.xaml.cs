using System.Windows;

namespace PharmacyApp;

public partial class ReportPeriodDialog : Window
{
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }

    public ReportPeriodDialog(DateTime startDate, DateTime endDate)
    {
        InitializeComponent();
        LanguageService.ApplyWindow(this);
        StartDatePicker.SelectedDate = startDate;
        EndDatePicker.SelectedDate = endDate;
        StartDate = startDate;
        EndDate = endDate;
    }

    private void Apply_Click(object sender, RoutedEventArgs e)
    {
        if (StartDatePicker.SelectedDate is null || EndDatePicker.SelectedDate is null)
            return;

        StartDate = StartDatePicker.SelectedDate.Value.Date;
        EndDate = EndDatePicker.SelectedDate.Value.Date;
        DialogResult = true;
    }
}
