using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Parasmani.Models;

namespace Parasmani.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public static readonly List<CourseViewModel> CourseList = new()
    {
        new CourseViewModel
        {
            Standard = "Standard 8",
            Title = "Maths & Science",
            Subjects = "Mathematics & General Science",
            Icon = "bi-lightbulb",
            Description = "Concept-building classes in Maths and Science that strengthen fundamentals for the higher standards ahead."
        },
        new CourseViewModel
        {
            Standard = "Standard 9",
            Title = "Maths & Science",
            Subjects = "Mathematics & General Science",
            Icon = "bi-calculator",
            Description = "Structured practice in Maths and Science with regular tests to build accuracy and speed."
        },
        new CourseViewModel
        {
            Standard = "Standard 10",
            Title = "Maths & Science",
            Subjects = "Mathematics & General Science",
            Icon = "bi-award",
            Description = "Board-exam focused Maths and Science coaching with previous-year papers and thorough revision."
        },
        new CourseViewModel
        {
            Standard = "Standard 11",
            Title = "Chemistry & Biology",
            Subjects = "Chemistry & Biology",
            Icon = "svg-flask",
            Description = "In-depth coverage of the Std 11 Chemistry and Biology syllabus with regular problem-solving and diagram practice."
        },
        new CourseViewModel
        {
            Standard = "Standard 12",
            Title = "Chemistry & Biology",
            Subjects = "Chemistry & Biology",
            Icon = "svg-flask",
            Description = "Complete Std 12 board syllabus with previous-year paper practice, numericals and revision test series."
        },
        new CourseViewModel
        {
            Standard = "Std 11 & 12",
            Title = "JEE / NEET / GUJCET Foundation",
            Subjects = "Chemistry & Biology",
            Icon = "svg-flask",
            Description = "Integrated board + competitive exam batch for JEE, NEET and GUJCET, combining Chemistry and Biology with regular mock tests and performance tracking."
        },
    };

    public static readonly List<FacultyViewModel> FacultyList = new()
    {
        new FacultyViewModel { Name = "Dr. Neel Sir", Subject = "Chemistry", Qualification = "PhD, M.Sc Chemistry", Experience = "Std 11-12 Science stream faculty", Initials = "NS" },
        new FacultyViewModel { Name = "Riddhi Mam", Subject = "Biology & Science", Qualification = "M.Sc Biology, B.Ed", Experience = "Std 8-12 Biology & Science faculty", Initials = "RM" },
    };


    // Real achievers taken from the result posters in the gallery below.
    public static readonly List<ResultHighlightViewModel> ResultList = new()
    {
        new ResultHighlightViewModel { Name = "Samvid Shah", Achievement = "Std 10 Science", Year = "2026", Percentage = "100/100", ImagePath = "~/images/gallery/science-100-samvid-shah.jpg", Initials = "SS" },
        new ResultHighlightViewModel { Name = "Shah Punya", Achievement = "Std 10 Maths", Year = "2025", Percentage = "100/100", ImagePath = "~/images/gallery/maths-topper-shah-punya.jpg", Initials = "SP" },
        new ResultHighlightViewModel { Name = "Bindi Shah", Achievement = "Std 10 Science", Year = "2024", Percentage = "100/100", ImagePath = "~/images/gallery/science-topper-bindi-shah.jpg", Initials = "BS" },
        new ResultHighlightViewModel { Name = "Monal Shah", Achievement = "Chemistry", Year = "", Percentage = "100/100", Initials = "MS", ImagePath = "data:image/jpeg;base64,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" },
        new ResultHighlightViewModel { Name = "Nishra Shah", Achievement = "Student of the Year - Science", Year = "", Percentage = "98/100" },
        new ResultHighlightViewModel { Name = "Yashvi Shah", Achievement = "Student of the Year - Science 99, Std Maths 95", Year = "", Percentage = "" },
        new ResultHighlightViewModel { Name = "Heny Thakarar", Achievement = "Class 10 CBSE Maths & Science", Year = "", Percentage = "39/40" },
        new ResultHighlightViewModel { Name = "Dhyan Vazir", Achievement = "Class XI Chemistry", Year = "", Percentage = "48/50" },
        new ResultHighlightViewModel { Name = "Jinay", Achievement = "Class 9 CBSE Maths", Year = "", Percentage = "79/80" },
    };

    // Latest weekly test toppers (update this list every week).
    public static readonly List<WeeklyResultGroupViewModel> WeeklyResults = new()
    {
        new WeeklyResultGroupViewModel
        {
            ClassLabel = "Std 12 (GM)", Subject = "Chemistry", TotalMarks = "100",
            Toppers = new()
            {
                new WeeklyTopperViewModel { Rank = 1, Name = "Apurva Darji", Marks = "" },
                new WeeklyTopperViewModel { Rank = 2, Name = "Meet Prajapati", Marks = "" },
            }
        },
        new WeeklyResultGroupViewModel
        {
            ClassLabel = "Std 10 (GSEB EM)", Subject = "Science", TotalMarks = "80",
            Toppers = new()
            {
                new WeeklyTopperViewModel { Rank = 1, Name = "Shah Priyanshi S.", Marks = "" },
                new WeeklyTopperViewModel { Rank = 2, Name = "Priyanshi Nagar", Marks = "" },
                new WeeklyTopperViewModel { Rank = 3, Name = "Bansari", Marks = "" },
            }
        },
        new WeeklyResultGroupViewModel
        {
            ClassLabel = "Std 10 (CBSE)", Subject = "Science", TotalMarks = "80",
            Toppers = new()
            {
                new WeeklyTopperViewModel { Rank = 1, Name = "Moxil P. Shah", Marks = "" },
                new WeeklyTopperViewModel { Rank = 2, Name = "Yajat Sharma", Marks = "" },
                new WeeklyTopperViewModel { Rank = 3, Name = "Shaurya Mehta", Marks = "" },
            }
        },
        new WeeklyResultGroupViewModel
        {
            ClassLabel = "Std 12 (EM)", Subject = "Chemistry", TotalMarks = "100",
            Toppers = new()
            {
                new WeeklyTopperViewModel { Rank = 1, Name = "Dhyan", Marks = "99" },
                new WeeklyTopperViewModel { Rank = 2, Name = "Hitarth", Marks = "86" },
                new WeeklyTopperViewModel { Rank = 3, Name = "Jiya", Marks = "80" },
            }
        },
        new WeeklyResultGroupViewModel
        {
            ClassLabel = "Std 11 (EM)", Subject = "Chemistry", TotalMarks = "35",
            Toppers = new()
            {
                new WeeklyTopperViewModel { Rank = 1, Name = "Aisha", Marks = "31" },
                new WeeklyTopperViewModel { Rank = 2, Name = "Dhvanit", Marks = "28" },
                new WeeklyTopperViewModel { Rank = 3, Name = "Kavan", Marks = "25" },
                new WeeklyTopperViewModel { Rank = 3, Name = "Jinay", Marks = "25" },
            }
        },
        new WeeklyResultGroupViewModel
        {
            ClassLabel = "Std 8 (DAV)", Subject = "Science", TotalMarks = "25",
            Toppers = new()
            {
                new WeeklyTopperViewModel { Rank = 1, Name = "Fagun", Marks = "21" },
                new WeeklyTopperViewModel { Rank = 2, Name = "Yashvi", Marks = "18" },
                new WeeklyTopperViewModel { Rank = 3, Name = "Haripriya", Marks = "15" },
            }
        },
        new WeeklyResultGroupViewModel
        {
            ClassLabel = "Std 10 (EM)", Subject = "Maths", TotalMarks = "80",
            Toppers = new()
            {
                new WeeklyTopperViewModel { Rank = 1, Name = "Hetansh", Marks = "74" },
                new WeeklyTopperViewModel { Rank = 2, Name = "Priyanshi Shah", Marks = "73" },
                new WeeklyTopperViewModel { Rank = 3, Name = "Bansari", Marks = "72" },
            }
        },
        new WeeklyResultGroupViewModel
        {
            ClassLabel = "Std 10 (CBSE)", Subject = "Maths", TotalMarks = "80",
            Toppers = new()
            {
                new WeeklyTopperViewModel { Rank = 1, Name = "Shaurya", Marks = "77" },
                new WeeklyTopperViewModel { Rank = 2, Name = "Moxil", Marks = "76" },
                new WeeklyTopperViewModel { Rank = 3, Name = "Yajat Sharma", Marks = "70" },
            }
        },
        new WeeklyResultGroupViewModel
        {
            ClassLabel = "Std 8 (GSEB)", Subject = "Maths", TotalMarks = "40",
            Toppers = new()
            {
                new WeeklyTopperViewModel { Rank = 1, Name = "Kriyanshi", Marks = "39" },
                new WeeklyTopperViewModel { Rank = 2, Name = "Tejasvi", Marks = "25" },
                new WeeklyTopperViewModel { Rank = 3, Name = "Dhanvi", Marks = "20" },
            }
        },
    };

    public static readonly List<StatViewModel> Stats = new()
    {
        new StatViewModel { Value = "5000+", Label = "Students Mentored", Icon = "bi-people-fill" },
        new StatViewModel { Value = "15+", Label = "Years of Excellence", Icon = "bi-calendar3" },
        new StatViewModel { Value = "4.9", Label = "Google Rating", Icon = "bi-star-fill" },
        new StatViewModel { Value = "Small", Label = "Batch Size", Icon = "bi-people" },
        new StatViewModel { Value = "Class 8-12", Label = "Grades Covered", Icon = "bi-mortarboard-fill" },
    };

    public const string InstituteAddress = "307B-308A, Sahjanand Plaza, above Fashion House, Freniben Desai Marg, near Hiral Complex, Ashoknagar Society, Bhattha, Paldi, Ahmedabad, Gujarat 380007";
    public const string InstitutePhone = "+91 80004 56649";
    public const string InstituteTimings = "Monday - Saturday: 7:00 AM - 9:30 PM, Sunday: 9:00 AM - 5:00 PM";

    // Verified from the institute's Google listing (link supplied by the institute).
    public const string GoogleReviewsUrl = "https://share.google/nVoyRhrPSC99Gdsww";
    public const double GoogleRating = 4.9;
    public const int GoogleReviewCount = 180;
    public const string WhatsAppEnquiryUrl = "https://wa.me/918000456649?text=Hello%20Parasmani%20Classes%2C%20I%20want%20to%20enquire%20about%20admission%2Fcourses.";

    // Real reviews copied from the institute's Google listing (checked 22 Dec 2026: 4.9 stars, 180 reviews).
    public static readonly List<GoogleReviewViewModel> GoogleReviews = new()
    {
        new GoogleReviewViewModel { ReviewerName = "Ankita Shah", Rating = 5, RelativeDate = "3 months ago", Text = "Their studies and extra practice is highly verified. This classes just feels like home… Even I got 80/80 in science 10th board exam." },
        new GoogleReviewViewModel { ReviewerName = "Rashid Ansari", Rating = 5, RelativeDate = "a year ago", Text = "Neel Sir's passion for teaching and dedication to his students truly shines… Much impressed with your smart board and innovative method of teaching." },
        new GoogleReviewViewModel { ReviewerName = "Hitesh Soni", Rating = 5, RelativeDate = "a year ago", Text = "We are really grateful to have you and Riddhi Ma'am as our teachers and mentors… thankful to you and the whole Parasmani family!!" },
        new GoogleReviewViewModel { ReviewerName = "Tathya Panchal", Rating = 5, RelativeDate = "a year ago", Text = "Parasmani Tuition Classes is a fantastic learning hub! Neel Sir's math and chemistry skills are excellent, and Riddhi Ma'am's science, biology, and physics expertise is truly commendable." },
        new GoogleReviewViewModel { ReviewerName = "Krishiv Trivedi", Rating = 5, RelativeDate = "a year ago", Text = "Neel sir is the best teacher… I am very grateful to be a part of Parasmani family. It is the best tuition classes." },
        new GoogleReviewViewModel { ReviewerName = "Deep Khatri", Rating = 5, RelativeDate = "a year ago", Text = "Sir and Ma'am teach with dedication, ensuring every student understands the concepts well. Their guidance and personal attention have truly made a difference." },
        new GoogleReviewViewModel { ReviewerName = "Savita Chandel", Rating = 5, RelativeDate = "2 years ago", Text = "He gives us best examples and knowledge with textual explanation and also with fun… Riddhi mam for biology, she teach biology very superb." },
        new GoogleReviewViewModel { ReviewerName = "Nimisha Modi", Rating = 5, RelativeDate = "2 years ago", Text = "The teaching of Neel sir and Riddhi ma'am is extraordinary… They conduct regular tests for students, which is very helpful to score well." },
        new GoogleReviewViewModel { ReviewerName = "Vandana", Rating = 5, RelativeDate = "5 years ago", Text = "Maths science were not so easy before my son join with Neel sir… Chapterwise exams, difficulties sessions, dayouts make our child more confident and disciplined." },
        new GoogleReviewViewModel { ReviewerName = "Yogini Khatri", Rating = 5, RelativeDate = "5 years ago", Text = "Best tuition classes in Paldi. Neel sir and Riddhi ma'am are very supportive… Regular tests and personal attention is given to every child." },
    };

    public static readonly List<GalleryPhotoViewModel> GalleryPhotos = new()
    {
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/neel-sir-digital-board-teaching.jpg", Title = "Teaching on the Digital Board", Caption = "Dr. Neel Sir explaining trigonometry on the digital board", AltText = "Dr. Neel Sir explaining trigonometry formulae on the digital board" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/neel-sir-explaining-to-class.jpg", Title = "Explaining in Class", Caption = "Dr. Neel Sir explaining to students in class", AltText = "Dr. Neel Sir explaining a concept to students seated in the classroom" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/neel-sir-students-whiteboard.jpg", Title = "With Our Students", Caption = "Dr. Neel Sir with students in the classroom", AltText = "Dr. Neel Sir with Parasmani students in front of the classroom whiteboard" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/neel-sir-students-whiteboard.jpg", Title = "Personal Attention", Caption = "Personal attention from Dr. Neel Sir", AltText = "Dr. Neel Sir with students in front of the whiteboard" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/science-100-samvid-shah.jpg", Title = "100/100 in Science", Caption = "Samvid Shah - 100/100 in Std 10 Science", AltText = "Samvid Shah Student of the Year Science 100 out of 100" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/maths-topper-shah-punya.jpg", Title = "Maths Topper", Caption = "Shah Punya - 100/100 in Std 10 Maths", AltText = "Shah Punya Std 10 Maths 100 out of 100 result poster" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/science-topper-bindi-shah.jpg", Title = "Science Topper", Caption = "Bindi Shah - 100/100 in Std 10 Science", AltText = "Bindi Shah Std 10 Science 100 out of 100 result poster" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/student-of-the-year.jpg", Title = "Student of the Year", Caption = "GSEB Class 10 topper - Science 98, S.Maths 98", AltText = "Parasmani GSEB Class 10 student of the year poster, Science 98 and S.Maths 98" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/student-of-the-year-yashvi.jpg", Title = "Student of the Year", Caption = "Yashvi Shah - Science 99, Std Maths 95", AltText = "Yashvi Shah student of the year poster" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/board-science-results-2024-25.jpg", Title = "Board Results 2024-25", Caption = "Std 10 Science results 2024-25", AltText = "Parasmani Std 10 Science board results 2024-25 list" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/chemistry-topper-grade11.jpg", Title = "Chemistry Achiever", Caption = "Grade XI Chemistry achiever - 48/50", AltText = "Grade XI Chemistry achiever Dhruv Khatri 48 out of 50" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/maths-achiever-jinay.jpg", Title = "Maths Achiever", Caption = "Jinay - 79/80 in Class 9 Maths", AltText = "Jinay Class 9 CBSE Maths achiever 79 out of 80" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/student-of-the-year-nishra-shah.jpg", Title = "Student of the Year", Caption = "Student of the Year - Nishra Shah (Science 98/100)", AltText = "Student of the Year Nishra Shah Science 98 out of 100" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/chemistry-topper-dhyan-vazir.jpg", Title = "Chemistry Topper", Caption = "Dhyan Vazir - Chemistry 48/50, Class XI", AltText = "Dhyan Vazir Class XI Chemistry topper 48 out of 50" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/science-maths-topper-heny-thakarar.jpg", Title = "Maths & Science Topper", Caption = "Heny Thakarar - Maths & Science 39/40", AltText = "Heny Thakarar Class 10 CBSE Maths and Science 39 out of 40" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/students-group-photo.jpg", Title = "Our Students", Caption = "Parasmani students together with Dr. Neel Sir", AltText = "Large group photo of Parasmani Classes students wearing Neel Sir caps" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/classroom-energy.jpg", Title = "Classroom Energy", Caption = "A lively Parasmani classroom", AltText = "Parasmani students enjoying in the classroom with Dr Neel Sir" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/maths-science-speciality.jpg", Title = "Our Speciality", Caption = "Focused Maths & Science teaching by Dr. Neel Sir", AltText = "Parasmani Classes poster about Maths and Science speciality" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/parasmani-parivaar-christmas.jpg", Title = "Parasmani Parivaar", Caption = "Parasmani Parivaar celebrations", AltText = "Parasmani Parivaar Christmas celebration with teachers and students" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/classroom-students-studying.jpg", Title = "Students in Class", Caption = "Students learning in the Parasmani classroom", AltText = "Parasmani students writing at desks in the classroom" },
    };

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Courses()
    {
        return View(CourseList);
    }

    public IActionResult Faculty()
    {
        return View(FacultyList);
    }

    public IActionResult Results()
    {
        return View(ResultList);
    }

    public IActionResult Gallery()
    {
        return View(GalleryPhotos);
    }

    [HttpGet]
    public IActionResult Contact()
    {
        return View(new ContactMessageViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Contact(ContactMessageViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _logger.LogInformation("Contact enquiry from {Name} ({Standard}) handed to WhatsApp", model.Name, model.Standard);

        // There is no mailbox/database behind this form yet, so hand the enquiry
        // straight to the institute's WhatsApp instead of only logging it.
        // The visitor confirms by pressing Send in WhatsApp.
        var lines = new List<string>
        {
            "Hello Parasmani Classes, I want to book a free demo class.",
            $"Name: {model.Name.Trim()}",
            $"Phone: {model.Phone.Trim()}",
            $"Standard: {model.Standard.Trim()}"
        };
        if (!string.IsNullOrWhiteSpace(model.Email))
        {
            lines.Add($"Email: {model.Email.Trim()}");
        }
        if (!string.IsNullOrWhiteSpace(model.Message))
        {
            lines.Add($"Message: {model.Message.Trim()}");
        }

        var text = Uri.EscapeDataString(string.Join("\n", lines));
        return Redirect($"https://wa.me/918000456649?text={text}");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
