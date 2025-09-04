using System.Collections.ObjectModel;
using TermsManager.Data;
using TermsManager.Models;

namespace TermsManager;

public partial class TermInfo : ContentPage
{
    private readonly Database _db;
    public ObservableCollection<Term> Terms { get; } = new();
    public TermInfo(Database db)
    {
        InitializeComponent();
        _db = db;
        TermsCollectionView.ItemsSource = Terms;
    }
    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NewTerm(_db));
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTerms();
    }
    private async Task LoadTerms()
    {
        try
        {
            var terms = await _db.GetTermsAsync();
            Terms.Clear();
            foreach (var term in terms)
            {
                Terms.Add(term);
            }
            Console.WriteLine($"Loaded {Terms.Count} terms from the database.");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to load terms: {ex.Message}", "OK");
        }
    }
    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        try
        {
            if (sender is Button { CommandParameter: int Id} )
            {
                var term = await _db.GetTermAsync(Id);
                if (term == null) return;
                var confirmation = await DisplayAlert("Confirm", $"Are you sure you want to delete {term.Title}?", "Yes", "No");
                if (!confirmation)
                {
                    return;
                }
                await _db.DeleteTermAsync(term);
                await LoadTerms();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to delete term: {ex.Message}", "OK");
        }
    }
    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: int Id })
        {
            var term = await _db.GetTermAsync(Id);
            if (term == null) return;
            await Navigation.PushAsync(new EditTerm(_db, term));
        }
    }
}
