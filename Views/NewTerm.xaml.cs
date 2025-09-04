using __XamlGeneratedCode__;
using TermsManager.Data;
using TermsManager.Global;
using TermsManager.Models;

namespace TermsManager;

public partial class NewTerm : ContentPage
{
    private Database _db;
    public NewTerm(Database db)
    {
        InitializeComponent();
        _db = db;
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        // Handle the cancel action, e.g., navigate back or clear fields
        Navigation.PopAsync();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            Term newTerm = new Term();
            newTerm.StartDate = StartDatePicker.Date;
            newTerm.EndDate = EndDatePicker.Date;
            newTerm.Title = TermTitle.Text;
            await _db.SaveTermAsync(newTerm);
            await DisplayAlert("Success", "New term saved", Globals.OK);
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert(Globals.ERROR, $"Failed to insert new term {ex.Message}", Globals.CANCEL);
        }
    }
}
