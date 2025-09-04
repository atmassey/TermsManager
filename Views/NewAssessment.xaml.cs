using TermsManager.Data;
using TermsManager.Models;
using TermsManager.Global;
using Plugin.LocalNotification;

namespace TermsManager;

public partial class NewAssessment : ContentPage
{   private readonly Database _db;
    private int CourseIdEntry;
    public NewAssessment(Database db, int id)
	{
		InitializeComponent();
        _db = db;
        CourseIdEntry = id;
    }
	private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async void OnSaveClicked(object sender, EventArgs e)
	{
		try
		{
			var assessment = new Assessment
            {
                CourseId = CourseIdEntry,
                Title = AssessmentTitle.Text,
                StartDate = AssessmentStartDatePicker.Date,
                EndDate = AssessmentEndDatePicker.Date,
                Type = AssessmentTypePicker.SelectedItem as string,
                Notifications = NotificationsCheckBox.IsChecked,
            };
            bool isValid = await AssessmentValidation();
            if (!isValid)
            {
                return;
            }
            await _db.SaveAssessmentAsync(assessment);
            await AssessmentNotifyHandler(assessment);
            await DisplayAlert("Success", "New assessment saved", "OK");
            await Navigation.PopAsync();
        }
        catch (ArgumentException ex)
        { Console.WriteLine(ex.Message);
            return;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to save new assessment: {ex.Message}", "Cancel");
        }
    }
    private async Task<bool> AssessmentValidation()
    {
        int paCount = 0;
        int oaCount = 0;
        bool perfType = false;
        bool objType = false;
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
        if (AssessmentTypePicker.SelectedItem as string == Globals.PERFORMANCE.ToUpper())
        {
            perfType = true;
        }
        if (AssessmentTypePicker.SelectedItem as string == Globals.OBJECTIVE.ToUpper())
        {
            objType = true;
        }
        // Check how many assessments are already saved for the course
        var assessments = await _db.GetAssessmentsByCourseIdAsync(CourseIdEntry);
        Console.WriteLine($"Total assessments {assessments.Count}");
        if (assessments.Count >= 2)
        {
            await DisplayAlert("Validation Error", "A maximum of two assessments can be saved for a course.", "OK");
            return false;
        }
        for(int i = 0; i < assessments.Count; i++)
        {
            if (assessments[i].Type as string == Globals.PERFORMANCE.ToUpper())
            {
                paCount++;
            }
            else if (assessments[i].Type as string == Globals.OBJECTIVE.ToUpper())
            {
                oaCount++;
            }
        }
        if ( oaCount > 0 && objType)
        {
            await DisplayAlert("Validation Error", "A maximum of one objective assessment can be saved for a course.", "OK");
            return false;
        }
        if (paCount > 0  && perfType)
        {
            await DisplayAlert("Validation Error", "A maximum of one performance assessment can be saved for a course.", "OK");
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