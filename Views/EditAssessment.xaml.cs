using TermsManager.Data;
using TermsManager.Models;
using TermsManager.Global;
using Plugin.LocalNotification;

namespace TermsManager;

public partial class EditAssessment : ContentPage
{
    private readonly Database _db;
    private int _assessmentId;
    private Assessment _assessment = null!;
    private bool _dataValidation = true;

    public EditAssessment(Database db, int assessmentId)
    {
        InitializeComponent();
        _db = db;
        _assessmentId = assessmentId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_assessment == null)
        {
            await LoadAssessment();
        }
    }

    private async Task LoadAssessment()
    {
        try
        {
            if (_assessmentId != 0) 
            {
                var assessment = await _db.GetAssessmentAsync(_assessmentId);
                if (assessment != null)
                {
                    _assessment = assessment;
                    AssessmentTitle.Text = _assessment.Title ?? string.Empty;
                    AssessmentStartDatePicker.Date = _assessment.StartDate;
                    AssessmentEndDatePicker.Date = _assessment.EndDate;
                    AssessmentTypePicker.SelectedItem = _assessment.Type ?? "None";
                    NotificationsCheckBox.IsChecked = _assessment.Notifications;
                }
                else
                {
                    await DisplayAlert("Error", "Assessment not found.", "OK");
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to load assessment: {ex.Message}", "OK");
        }
    }
    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (_assessment == null)
        {
            await DisplayAlert("Error", "Assessment not loaded", "OK");
            return;
        }
        try
        {
            _assessment.Id = _assessmentId;
            _assessment.Title = AssessmentTitle.Text;
            _assessment.StartDate = AssessmentStartDatePicker.Date;
            _assessment.EndDate = AssessmentEndDatePicker.Date;
            _assessment.Type = AssessmentTypePicker.SelectedItem?.ToString();
            _assessment.Notifications = NotificationsCheckBox.IsChecked;
            bool isValid = await AssessmentValidation();
            if (!isValid)
            {
                Console.WriteLine("Data validation failed, not saving assessment.");
                return;
            }
            await _db.SaveAssessmentAsync(_assessment);
            await AssessmentNotifyHandler(_assessment);
            await DisplayAlert("Success", "Assessment updated", "OK");
            await Navigation.PopAsync();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to update assessment: {ex.Message}", "Cancel");
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_assessment == null)
        {
            await DisplayAlert("Error", "Assessment not loaded", "OK");
            return;
        }
        bool confirm = await DisplayAlert("Confirm Delete", "Are you sure you want to delete this assessment?", "Yes", "No");
        if (confirm)
        {
            try
            {
                await _db.DeleteAssessmentAsync(_assessment);
                await DisplayAlert("Success", "Assessment deleted", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to delete assessment: {ex.Message}", "OK");
            }
        }
    }
    private async Task<bool> AssessmentValidation()
    {
        Console.Write("Validating assessments..");
        if (string.IsNullOrWhiteSpace(AssessmentTitle.Text))
        {
            await DisplayAlert("Validation Error", "Assessment title cannot be empty.", "OK");
            return false;
        }
        if (AssessmentStartDatePicker.Date > AssessmentEndDatePicker.Date)
        {
            await DisplayAlert("Validation Error", "Start date cannot be after end date.", "OK");
            return false;
        }
        if (AssessmentTypePicker.SelectedItem == null)
        {
            await DisplayAlert("Validation Error", "Please select an assessment type.", "OK");
            return false;
        }
        return true;
    }
    private static async Task AssessmentNotifyHandler(Assessment a)
    {
        if (!a.Notifications)
        {
            Console.WriteLine("Notifications are disabled for this course.");
            return;
        }
        // Check if notifications are enabled
        if (!await LocalNotificationCenter.Current.AreNotificationsEnabled())
        {
            await LocalNotificationCenter.Current.RequestNotificationPermission();
        }
        // Check if the course is in the past or upcoming
        if (a.StartDate < DateTime.Now && a.EndDate < DateTime.Now)
        {
            await NotifyPast(a);
        }
        else
        {
            await NotifyUpcoming(a);
        }
    }

    private static async Task NotifyPast(Assessment a)
    {
        // Notify the start time if in the past
        var startNotification = new NotificationRequest
        {
            NotificationId = Globals.RandomNumber(),
            Title = "Assessment Started",
            Description = $"Your course {a.Title} started on {a.StartDate.ToString("MMMM dd, yyyy")}!",
            Schedule = new NotificationRequestSchedule
            {
                NotifyTime = DateTime.Now.AddSeconds(3)
            }
        };
        await LocalNotificationCenter.Current.Show(startNotification);

        // Notify the end time if in the past
        var endNotification = new NotificationRequest
        {
            NotificationId = Globals.RandomNumber(),
            Title = "Assessment Ended",
            Description = $"Your assessment {a.Title} ended on {a.EndDate.ToString("MMMM dd, yyyy")}!",
            Schedule = new NotificationRequestSchedule
            {
                NotifyTime = DateTime.Now.AddSeconds(3)
            }
        };
        await LocalNotificationCenter.Current.Show(endNotification);
    }
    private static async Task NotifyUpcoming(Assessment a)
    {
        // Notify the start time if in the future
        var startNotification = new NotificationRequest
        {
            NotificationId = Globals.RandomNumber(),
            Title = "Upcoming Assessment Start",
            Description = $"Your assessment {a.Title} will start on {a.StartDate.ToString("MMMM dd, yyyy")}!",
            Schedule = new NotificationRequestSchedule
            {
                NotifyTime = DateTime.Now.AddSeconds(3)
            }
        };
        await LocalNotificationCenter.Current.Show(startNotification);

        // Notify the end time if in the future
        var endNotification = new NotificationRequest
        {
            NotificationId = Globals.RandomNumber(),
            Title = "Upcoming Assessment End",
            Description = $"Your assessment {a.Title} will end on {a.EndDate.ToString("MMMM dd, yyyy")}!",
            Schedule = new NotificationRequestSchedule
            {
                NotifyTime = DateTime.Now.AddSeconds(3)
            }
        };
        await LocalNotificationCenter.Current.Show(endNotification);
    }
}
