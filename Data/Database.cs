using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TermsManager.Global;
using TermsManager.Models;

namespace TermsManager.Data
{
    public class Database
    {
        public const string DatabaseName = "term_manager.db3";
        private bool _init;
        private SQLiteAsyncConnection _conn = null!;

        public const SQLite.SQLiteOpenFlags Flags =
            SQLite.SQLiteOpenFlags.ReadWrite |
            SQLite.SQLiteOpenFlags.Create |
            SQLite.SQLiteOpenFlags.SharedCache;

        public static string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DatabaseName);

        private async Task Init()
        {
            try
            {
                if (_init || _conn != null)
                    return;

                _conn = new SQLiteAsyncConnection(DatabasePath, Flags);

                await _conn.CreateTableAsync<Term>();
                Console.WriteLine("Term table created successfully.");
                await _conn.CreateTableAsync<Course>();
                Console.WriteLine("Course table created successfully.");
                await _conn.CreateTableAsync<Assessment>();
                Console.WriteLine("Assessment table created successfully.");

                _init = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing database: {ex.Message}");
                throw;
            }
        }
        public async Task<List<Term>> GetTermsAsync()
        {
            await Init();
            return await _conn.Table<Term>().ToListAsync();
        }
        public async Task<Term?> GetTermAsync(int id)
        {
            await Init();
            return await _conn.Table<Term>().FirstOrDefaultAsync(t => t.Id == id);
        }
        public async Task<int> SaveTermAsync(Term term)
        {
            await Init();
            if (term.Id != 0)
            {
                return await _conn.UpdateAsync(term);
            }
            else
            {
                return await _conn.InsertAsync(term);
            }
        }
        public async Task<int> GetTermIdAsync(string title)
        {
            await Init();
            var term = await _conn.Table<Term>().FirstOrDefaultAsync(t => t.Title == title);
            return term?.Id ?? 0;
        }
        public async Task<int> DeleteTermAsync(Term term)
        {
            await Init();
            return await _conn.DeleteAsync(term);
        }
        public async Task<List<Assessment>> GetAssessmentsAsync()
        {
            await Init();
            return await _conn.Table<Assessment>().ToListAsync();
        }
        public async Task<Assessment?> GetAssessmentAsync(int id)
        {
            await Init();
            return await _conn.Table<Assessment>().FirstOrDefaultAsync(a => a.Id == id);
        }
        public async Task<List<Assessment>> GetAssessmentsByCourseIdAsync(int courseId)
        {
            await Init();
            return await _conn.Table<Assessment>().Where(a => a.CourseId == courseId).ToListAsync();
        }
        public async Task<int> SaveAssessmentAsync(Assessment assessment)
        {
            await Init();
            if (assessment.Id != 0)
            {
                return await _conn.UpdateAsync(assessment);
            }
            else
            {
                return await _conn.InsertAsync(assessment);
            }
        }
        public async Task<int> DeleteAssessmentAsync(Assessment assessment)
        {
            await Init();
            return await _conn.DeleteAsync(assessment);
        }
        public async Task<List<Course>> GetCoursesAsync()
        {
            await Init();
            return await _conn.Table<Course>().ToListAsync();
        }
        public async Task<Course?> GetCourseAsync(int id)
        {
            await Init();
            return await _conn.Table<Course>().FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task DbInit()
        {
            await Init();
            // Check if the database is already initialized
            var terms = await _conn.Table<Term>().ToListAsync();
            if (terms.Count > 0)
            {
                Console.WriteLine("Database already initialized.");
                return;
            }
            // Check if there are any courses in the database
            var courses = await _conn.Table<Course>().ToListAsync();
            if (courses.Count > 0)
            {
                Console.WriteLine("Courses already exist in the database.");
                return;
            }
        }
        public async Task<int> SaveCourseAsync(Course course)
        {
            await Init();
            if (course.Id != 0)
            {
                return await _conn.UpdateAsync(course);
            }
            else
            {
                return await _conn.InsertAsync(course);
            }
        }
        public async Task<int> GetCourseIdAsync(string title)
        {
            await Init();
            var course = await _conn.Table<Course>().FirstOrDefaultAsync(c => c.Title == title);
            return course?.Id ?? 0;
        }
        public async Task<int> DeleteCourseAsync(Course course)
        {
            await Init();
            return await _conn.DeleteAsync(course);
        }
        public async Task DbSeed()
        {
            try
            {
                await Init();
                // Check if there is any data in database before running this method
                var termsLocal = await GetTermsAsync();
                if (termsLocal.Count > 0)
                {
                    Console.WriteLine("Terms already exist in the database.");
                    return;
                }
                DateTime today = DateTime.Now;
                var term1 = new Term
                {
                    Title = "Fall 2025",
                    StartDate = today.AddDays(2),
                    EndDate = today.AddMonths(6)
                };
                await _conn.InsertAsync(term1);
                var course1 = new Course
                {
                    Title = "Mobile App Development",
                    Notes = "Study .Net Maui well",
                    InstructorName = "Anika Patel",
                    InstructorPhone = "555-123-4567",
                    InstructorEmail = "anika.patel@strimeuniversity.edu",
                    StartDate = today.AddDays(2),
                    EndDate = today.AddMonths(2),
                    TermId = term1.Id,
                    Status = Globals.IN_PROGRESS,
                    Notifications = true
                };
                await _conn.InsertAsync(course1);
                var assessment1 = new Assessment
                {
                    Title = "Objective Assessment",
                    StartDate = today.AddDays(5),
                    EndDate = today.AddDays(10),
                    CourseId = course1.Id,
                    Type = Globals.OBJECTIVE.ToUpper(),
                    Notifications = true
                };
                await _conn.InsertAsync(assessment1);
                var assessment2 = new Assessment
                {
                    Title = "Performance Assessment",
                    StartDate = today.AddDays(15),
                    EndDate = today.AddDays(20),
                    CourseId = course1.Id,
                    Type = Globals.PERFORMANCE.ToUpper(),
                    Notifications = true
                };
                await _conn.InsertAsync(assessment2);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading terms: {ex.Message}");
            }
        }
    }
}
