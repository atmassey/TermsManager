using TermsManager.Data;
using TermsManager.Models;
using TermsManager.Global;
using System.Collections.ObjectModel;

namespace TermsManager;

public partial class EditTerm : ContentPage
{
    private readonly Database _db;
    private Term _term;
    private ObservableCollection<Course> _courses = new();
    public EditTerm(Database db, Term term)
	{
		InitializeComponent();
        _db = db;
        _term = term;

        StartDatePicker.Date = _term.StartDate;
        EndDatePicker.Date = _term.EndDate;
        TermTitle.Text = _term.Title;

        CourseCollectionView.ItemsSource = _courses;
    }
    private void OnCancelClicked(object sender, EventArgs e)
    {
        // Handle the cancel action, e.g., navigate back or clear fields
        Navigation.PopAsync();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCourses();
    }
    private async Task LoadCourses()
    {
        _courses.Clear();
        var allCourses = await _db.GetCoursesAsync();
        foreach (var course in allCourses.Where(c => c.TermId == _term.Id))
        {
            _courses.Add(course);
        }
    }
    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            Term newTerm = new Term();
            newTerm.Id = _term.Id;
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
    private async void OnAddCourseClicked(object sender, EventArgs e)
    {
        try
        {
            await Navigation.PushAsync(new NewCourse(_db, _term));
        }
        catch (Exception ex)
        {
            await DisplayAlert(Globals.ERROR, $"Failed to navigate to add course: {ex.Message}", Globals.CANCEL);
        }
    }
    private async void OnEditClicked(object sender, EventArgs e)
    {
        try
        {
            if (sender is Button { CommandParameter: int Id})
            {
                await Navigation.PushAsync(new Views.EditCourse(_db, Id));
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert(Globals.ERROR, $"Failed to navigate to edit course: {ex.Message}", Globals.CANCEL);
        }
    }
    private async void OnDeleteTermClicked(object sender, EventArgs e)
    {
        try
        {
            var confirmation = await DisplayAlert("Confirm", $"Are you sure you want to delete the term {_term.Title}?", "Yes", "No");
            if (!confirmation)
            {
                return;
            }
            await _db.DeleteTermAsync(_term);
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert(Globals.ERROR, $"Failed to delete term: {ex.Message}", Globals.CANCEL);
        }
    }
    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        try
        {
            if (sender is Button { CommandParameter: int Id })
            {
                var lcourse = await _db.GetCourseAsync(Id);
                if (lcourse != null)
                {
                    var confirmation = await DisplayAlert("Confirm", $"Are you sure you want to delete {lcourse.Title}?", "Yes", "No");
                    if (!confirmation)
                    {
                        return;
                    }
                    await _db.DeleteCourseAsync(lcourse);
                    await LoadCourses();
                }
                else
                {
                    await DisplayAlert(Globals.ERROR, "Course not found.", Globals.CANCEL);
                }
            }
        }

        catch (Exception ex)
        {
            await DisplayAlert(Globals.ERROR, $"Failed to delete course: {ex.Message}", Globals.CANCEL);
        }
    }
}