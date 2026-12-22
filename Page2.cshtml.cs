
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Jameaty.Data;
using Jameaty.Models;

namespace Jameaty.Pages
{
    public class Page2Model : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public Page2Model(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<StudentActivity> Tasks { get; set; } = new();
        public List<StudentActivity> Exams { get; set; } = new();

        public List<string> Notifications { get; set; } = new();

        // إحصائيات إنجاز الطالب
        public int TotalActivities => Tasks.Count + Exams.Count;

        public int CompletedActivities =>
            Tasks.Concat(Exams).Count(a => a.Status == "مكتملة");

        public int RemainingActivities =>
            TotalActivities - CompletedActivities;

        public int ProgressPercentage =>
            TotalActivities == 0
                ? 0
                : (CompletedActivities * 100) / TotalActivities;

        [BindProperty]
        public StudentActivity NewActivity { get; set; } = new();

        [BindProperty]
        public ContactMessage NewMessage { get; set; } = new();

        [TempData]
        public string? ContactSuccess { get; set; }

        [TempData]
        public bool ShowCelebration { get; set; }

        [BindProperty]
        public StudentActivity EditActivity { get; set; } = new();

        public async Task OnGetAsync()
        {
            await LoadActivitiesAsync();
        }

        // إضافة مهمة أو اختبار
        public async Task<IActionResult> OnPostAddAsync()
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return RedirectToPage("/Account");
            }

            ModelState.Clear();

            if (string.IsNullOrWhiteSpace(NewActivity.Title))
            {
                ModelState.AddModelError(
                    "NewActivity.Title",
                    "يرجى إدخال عنوان المهمة أو الاختبار.");
            }

            if (NewActivity.Type != "Task" &&
                NewActivity.Type != "Exam")
            {
                ModelState.AddModelError(
                    "NewActivity.Type",
                    "اختاري نوع النشاط.");
            }

            if (NewActivity.DueDate == default)
            {
                ModelState.AddModelError(
                    "NewActivity.DueDate",
                    "يرجى اختيار التاريخ.");
            }

            if (!ModelState.IsValid)
            {
                await LoadActivitiesAsync();
                return Page();
            }

            var activity = new StudentActivity
            {
                Title = NewActivity.Title.Trim(),
                Description = NewActivity.Description,
                DueDate = NewActivity.DueDate,
                Type = NewActivity.Type,
                Status = "قيد الإنجاز",
                UserId = userId
            };

            _context.StudentActivities.Add(activity);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        // تعديل مهمة أو اختبار مع الاحتفال عند الإكمال
        public async Task<IActionResult> OnPostEditAsync()
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return RedirectToPage("/Account");
            }

            var activity = await _context.StudentActivities
                .FirstOrDefaultAsync(a =>
                    a.Id == EditActivity.Id &&
                    a.UserId == userId);

            if (activity == null)
            {
                return NotFound();
            }

            ModelState.Clear();

            if (string.IsNullOrWhiteSpace(EditActivity.Title))
            {
                ModelState.AddModelError(
                    "EditActivity.Title",
                    "يرجى إدخال عنوان النشاط.");
            }

            if (EditActivity.Type != "Task" &&
                EditActivity.Type != "Exam")
            {
                ModelState.AddModelError(
                    "EditActivity.Type",
                    "نوع النشاط غير صحيح.");
            }

            if (EditActivity.DueDate == default)
            {
                ModelState.AddModelError(
                    "EditActivity.DueDate",
                    "يرجى اختيار التاريخ.");
            }

            if (!ModelState.IsValid)
            {
                await LoadActivitiesAsync();
                return Page();
            }

            // التحقق من الحالة السابقة
            bool wasNotCompleted = activity.Status != "مكتملة";

            activity.Title = EditActivity.Title.Trim();
            activity.Description = EditActivity.Description;
            activity.DueDate = EditActivity.DueDate;
            activity.Type = EditActivity.Type;
            activity.Status = EditActivity.Status;

            await _context.SaveChangesAsync();

            // إظهار الاحتفال عند إكمال المهمة لأول مرة
            if (wasNotCompleted &&
                activity.Status == "مكتملة")
            {
                ShowCelebration = true;
            }

            return RedirectToPage();
        }

        // حذف مهمة أو اختبار
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return RedirectToPage("/Account");
            }

            var activity = await _context.StudentActivities
                .FirstOrDefaultAsync(a =>
                    a.Id == id &&
                    a.UserId == userId);

            if (activity == null)
            {
                return NotFound();
            }

            _context.StudentActivities.Remove(activity);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        // استقبال رسالة التواصل وحفظها
        public async Task<IActionResult> OnPostContactAsync()
        {
            ModelState.Clear();

            if (string.IsNullOrWhiteSpace(NewMessage.Name))
                ModelState.AddModelError("NewMessage.Name", "يرجى إدخال الاسم.");

            if (string.IsNullOrWhiteSpace(NewMessage.Email))
                ModelState.AddModelError("NewMessage.Email", "يرجى إدخال البريد الإلكتروني.");

            if (string.IsNullOrWhiteSpace(NewMessage.Subject))
                ModelState.AddModelError("NewMessage.Subject", "يرجى إدخال الموضوع.");

            if (string.IsNullOrWhiteSpace(NewMessage.Message))
                ModelState.AddModelError("NewMessage.Message", "يرجى كتابة الرسالة.");

            if (!ModelState.IsValid)
            {
                await LoadActivitiesAsync();
                return Page();
            }

            NewMessage.Name = NewMessage.Name.Trim();
            NewMessage.Email = NewMessage.Email.Trim();
            NewMessage.Subject = NewMessage.Subject.Trim();
            NewMessage.Message = NewMessage.Message.Trim();
            NewMessage.SentAt = DateTime.Now;

            _context.ContactMessages.Add(NewMessage);
            await _context.SaveChangesAsync();

            ContactSuccess = "تم إرسال رسالتك وحفظها بنجاح.";

            return RedirectToPage();
        }

        // تحميل أنشطة الطالب
        private async Task LoadActivitiesAsync()
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return;
            }

            var activities = await _context.StudentActivities
                .Where(a => a.UserId == userId)
                .ToListAsync();

            Tasks = activities
                .Where(a => a.Type == "Task")
                .ToList();

            Exams = activities
                .Where(a => a.Type == "Exam")
                .ToList();

            CheckNotifications(activities);
        }

        // فحص المواعيد وإنشاء الإشعارات
        private void CheckNotifications(List<StudentActivity> activities)
        {
            Notifications.Clear();

            var today = DateTime.Today;

            foreach (var activity in activities)
            {
                if (activity.Status == "مكتملة")
                {
                    continue;
                }

                var daysLeft =
                    (activity.DueDate.Date - today).Days;

                string activityName =
                    activity.Type == "Exam" ? "الاختبار" : "المهمة";

                if (daysLeft >= 0 && daysLeft <= 3)
                {
                    Notifications.Add(
                        $"موعد {activityName} «{activity.Title}» بعد {daysLeft} يوم.");
                }
                else if (daysLeft < 0)
                {
                    Notifications.Add(
                        $"انتهى موعد {activityName} «{activity.Title}» ولم تُنجز بعد.");
                }
            }
        }
    }
}
