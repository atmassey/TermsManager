using Plugin.LocalNotification;
using System.Net.Mail;
using TermsManager.Data;
using TermsManager.Models;
using TermsManager.Global;

namespace TermsManager;

public partial class NewCourse : ContentPage
{
	private readonly Database _db;
    private Term _term;
    public NewCourse(Database db, Term term)
	{
		InitializeComponent();
        _db = db;
        BindingContext = this;
        _term = term;
    }
    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            var course = new Course
            {
                Title = CourseTitle.Text,
                StartDate = CourseStartDatePicker.Date,
                EndDate = CourseEndDatePicker.Date,
                TermId = _term.Id,
                InstructorEmail = InstructorEmail.Text,
                Notes = CourseNotes.Text,
                InstructorName = InstructorName.Text,
                InstructorPhone = InstructorPhone.Text,
                Notifications = NotificationsCheckBox.IsChecked,
                Status = CourseStatusPicker.SelectedItem?.ToString(),
            };
            bool isValid = await CourseValidation();
            if (!isValid)
            {
                return;
            }
            await _db.SaveCourseAsync(course);
            await CourseNotifyHandler(course);
            await DisplayAlert("Success", "New course saved", "OK");
            await Navigation.PopAsync();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to save new course: {ex.Message}", "Cancel");
        }
    }
    private async Task<bool> CourseValidation()
    {
        // Add validation logic here if needed
        // For example, check if the course title is empty or dates are valid
        if (string.IsNullOrWhiteSpace(CourseTitle.Text))
        {
            await DisplayAlert("Validation Error", "Course title cannot be empty.", "OK");
            return false;
        }
        if (CourseStartDatePicker.Date > CourseEndDatePicker.Date)
        {
            await DisplayAlert("Validation Error", "Start date cannot be after end date.", "OK");
            return false;
        }
        // Check for a null email address
        if (string.IsNullOrWhiteSpace(InstructorEmail.Text))
        {
            await DisplayAlert("Validation Error", "Please enter an email address.", "OK");
            return false;
        }
        // Check for a valid email address
        if (!IsValidEmail(InstructorEmail.Text))
        {
            await DisplayAlert("Validation Error", "Please enter a valid email address", "OK");
            return false;
        }
        if (string.IsNullOrWhiteSpace(InstructorName.Text))
        {
            await DisplayAlert("Validation Error", "Instructor name cannot be empty.", "OK");
            return false;
        }
        return true;
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var trimmedEmail = email.Trim();
            if (trimmedEmail.EndsWith("."))
            {
                return false;
            }
            var addr = new MailAddress(trimmedEmail);
            return addr.Address == trimmedEmail;
        }
        catch
        {
            return false;
        }
    }

    private static async Task CourseNotifyHandler(Course c)
    {
        if (!c.Notifications)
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
        if (c.StartDate < DateTime.Now && c.EndDate < DateTime.Now)
        {
            await NotifyPast(c);
        }
        else
        {
            await NotifyUpcoming(c);
        }
    }

    private static async Task NotifyPast(Course c)
    {
        // Notify the start time if in the past
        var startNotification = new NotificationRequest
        {
            NotificationId = Globals.RandomNumber(),
            Title = "Course Started",
            Description = $"Your course {c.Title} started on {c.StartDate.ToString("MMMM dd, yyyy")}!",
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
            Title = "Course Ended",
            Description = $"Your course {c.Title} ended on {c.EndDate.ToString("MMMM dd, yyyy")}!",
            Schedule = new NotificationRequestSchedule
            {
                NotifyTime = DateTime.Now.AddSeconds(3)
            }
        };
        await LocalNotificationCenter.Current.Show(endNotification);
    }
    private static async Task NotifyUpcoming(Course c)
    {
        // Notify the start time if in the future
        var startNotification = new NotificationRequest
        {
            NotificationId = Globals.RandomNumber(),
            Title = "Upcoming Course Start",
            Description = $"Your course {c.Title} will start on {c.StartDate.ToString("MMMM dd, yyyy")}!",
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
            Title = "Upcoming Course End",
            Description = $"Your course {c.Title} will end on {c.EndDate.ToString("MMMM dd, yyyy")}!",
            Schedule = new NotificationRequestSchedule
            {
                NotifyTime = DateTime.Now.AddSeconds(3)
            }
        };
        await LocalNotificationCenter.Current.Show(endNotification);
    }

}