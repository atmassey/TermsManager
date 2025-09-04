using TermsManager.Data;
using TermsManager.Models;
using System.Net.Mail;
using System.Collections.ObjectModel;
using Plugin.LocalNotification;
using TermsManager.Global;
using TermsManager.Global;
namespace TermsManager.Views;

public partial class EditCourse : ContentPage
{
    private Course? _course;
    private ObservableCollection<Assessment> _assessments = new();
    private readonly Database _db;
    private int courseId;
    public EditCourse(Database db, int CourseId)
    {
        InitializeComponent();
        _db = db;
        AssessmentCollectionView.ItemsSource = _assessments;
        courseId = CourseId;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_course == null)
        {
            await LoadCourseAsync(courseId);
            await LoadAssessments();
        }
        await LoadAssessments();
    }
    private async Task LoadCourseAsync(int courseId)
    {
        _course = await _db.GetCourseAsync(courseId);
        if (_course != null)
        {
            CourseTitle.Text = _course.Title ?? string.Empty;
            CourseStartDatePicker.Date = _course.StartDate;
            CourseEndDatePicker.Date = _course.EndDate;
            CourseStatusPicker.SelectedItem = _course.Status ?? "Planned";
            InstructorName.Text = _course.InstructorName ?? string.Empty;
            InstructorPhone.Text = _course.InstructorPhone ?? string.Empty;
            InstructorEmail.Text = _course.InstructorEmail ?? string.Empty;
            CourseNotes.Text = _course.Notes ?? string.Empty;
            NotificationsCheckBox.IsChecked = _course.Notifications;
        }
    }
    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
    private async Task LoadAssessments()
    {
        _assessments.Clear();
        var allAssessments = await _db.GetAssessmentsAsync();

        // Ensure _course is not null before accessing its Id property
        if (_course != null)
        {
            foreach (var assessment in allAssessments.Where(a => a.CourseId == _course.Id))
            {
                _assessments.Add(assessment);
            }
            Console.WriteLine("Added assessments for course");
        }
    }
       
    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (_course == null)
        {
            await DisplayAlert("Error", "Course not loaded", "OK");
            return;
        }
        // Validate course data before saving
        bool isValid = await CourseValidation();
        if (!isValid)
        {
            Console.WriteLine("Data validation failed, not saving course.");
            return;
        }
        try
        {
            _course.Title = CourseTitle.Text;
            _course.StartDate = CourseStartDatePicker.Date;
            _course.EndDate = CourseEndDatePicker.Date;
            _course.Status = CourseStatusPicker.SelectedItem?.ToString();
            _course.InstructorName = InstructorName.Text;
            _course.InstructorEmail = InstructorEmail.Text;
            _course.InstructorPhone = InstructorPhone.Text;
            _course.Notes = CourseNotes.Text;
            _course.Notifications = NotificationsCheckBox.IsChecked;
            await _db.SaveCourseAsync(_course);
            await CourseNotifyHandler(_course);
            await DisplayAlert("Success", "Course updated", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to save course: {ex.Message}", "Cancel");
        }
    }
    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_course == null)
        {
            await DisplayAlert("Error", "Course not loaded", "OK");
            return;
        }
        var confirm = await DisplayAlert("Confirm Delete", "Are you sure you want to delete this course?", "Yes", "No");
        if (confirm)
        {
            try
            {
                await _db.DeleteCourseAsync(_course);
                await DisplayAlert("Success", "Course deleted", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to delete course: {ex.Message}", "Cancel");
            }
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
        // Check for a valid email address
        if (string.IsNullOrWhiteSpace(InstructorEmail.Text) || !IsValidEmail(InstructorEmail.Text))
        {
            await DisplayAlert("Validation Error", "Please enter a valid email address.", "OK");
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
            var addr = new MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
    private async void OnAddAssessmentClicked(object sender, EventArgs e)
    {
        if (_course == null)
        {
            await DisplayAlert("Error", "Course not loaded", "OK");
            return;
        }
        await Navigation.PushAsync(new NewAssessment(_db, _course.Id));
    }
    private async void OnDeleteAssessmentClicked(object sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: int Id })
        {
            var assessment = await _db.GetAssessmentAsync(Id);
            if (assessment == null) return;
            var confirmation = await DisplayAlert("Confirm", $"Are you sure you want to delete {assessment.Title}?", "Yes", "No");
            if (!confirmation)
            {
                return;
            }
            try
            {
                await _db.DeleteAssessmentAsync(assessment);
                await LoadAssessments();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to delete assessment: {ex.Message}", "OK");
            }
        }
    }
    private async void OnEditAssessmentClicked(object sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: int Id })
        {
            var assessment = await _db.GetAssessmentAsync(Id);
            if (assessment == null) return;
            await Navigation.PushAsync(new EditAssessment(_db, assessment.Id));
        }
    }
    private static async Task CourseNotifyHandler(Course c)
    {
        if (!c.Notifications)
        {
            Console.WriteLine("Notifications are disabled for this course.");
            return;
        }
        // Check if the course is in the past or upcoming
        if (c.StartDate < DateTime.Now || c.EndDate < DateTime.Now)
        {
            await NotifyPast(c);
        }
        else
        {
            await NotifyUpcoming(c);
        }
    }

    private static async Task NotifyPast(Course c) {
        // Notify the start time if in the past
        var startNotification = new NotificationRequest
        {   NotificationId = Globals.RandomNumber(),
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
        {   NotificationId = Globals.RandomNumber(),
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

    private async void OnShareClicked(object sender, EventArgs e)
    {
        await OnShareClickedAsync();
    }

    private async Task OnShareClickedAsync()
    {
        if (string.IsNullOrEmpty(CourseNotes.Text))
        {
            await DisplayAlert("Error", "No Notes to Share", "OK");
            return;
        }
        string notes = CourseNotes.Text;
        // Share notes as text
        await Share.RequestAsync(new ShareTextRequest
        {
            Text = notes,
            Title = "Share Course Notes"
        });
    }
}
