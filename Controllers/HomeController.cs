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
        new ResultHighlightViewModel { Name = "Monal Shah", Achievement = "Chemistry", Year = "", Percentage = "100/100", Initials = "MS", ImagePath = "~/images/gallery/chemistry-100-monal-shah.jpg" },
        new ResultHighlightViewModel { Name = "Nishra Shah", Achievement = "Student of the Year - Science", Year = "", Percentage = "98/100" },
        new ResultHighlightViewModel { Name = "Yashvi Shah", Achievement = "Student of the Year - Science 99, Std Maths 95", Year = "", Percentage = "" },
        new ResultHighlightViewModel { Name = "Heny Thakarar", Achievement = "Class 10 CBSE Maths & Science", Year = "", Percentage = "39/40" },
        new ResultHighlightViewModel { Name = "Dhyan Vazir", Achievement = "Class XI Chemistry", Year = "", Percentage = "48/50" },
        new ResultHighlightViewModel { Name = "Jinay", Achievement = "Class 9 CBSE Maths", Year = "", Percentage = "79/80" },
    };

    public static readonly List<StatViewModel> Stats = new()
    {
        new StatViewModel { Value = "5000+", Label = "Students Mentored", Icon = "bi-people-fill" },
        new StatViewModel { Value = "15+", Label = "Years of Excellence", Icon = "bi-calendar3" },
        new StatViewModel { Value = "4.9", Label = "Google Rating", Icon = "bi-star-fill" },
        new StatViewModel { Value = "Small", Label = "Batch Size", Icon = "bi-people" },
        new StatViewModel { Value = "Class 8-12", Label = "Grades Covered", Icon = "bi-mortarboard-fill" },
    };

    public const string InstituteAddress = "Shree Sahjananand Plaza, Freniben Desai Marg, near Hiral Complex, Ashoknagar Society, Bhatta, Paldi, Ahmedabad, Gujarat 380007";
    public const string InstitutePhone = "+91 80004 56649";
    public const string InstituteTimings = "Monday - Saturday: 7:00 AM - 10:00 PM, Sunday: 9:00 AM - 1:00 PM";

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
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/neel-sir-whiteboard-explaining.jpg", Title = "Smart Board Geometry", Caption = "Geometry explained on the smart board", AltText = "Teacher explaining geometry triangles on the smart board" },
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/neel-sir-teaching-equation.jpg", Title = "Smart Board Teaching", Caption = "Solving equations on the smart board", AltText = "Dr. Neel Sir solving a quadratic equation on the smart board" },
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
        new GalleryPhotoViewModel { ImagePath = "~/images/gallery/classroom-students-writing.jpg", Title = "Inside the Classroom", Caption = "Students focused during class", AltText = "Parasmani students writing and studying at desks in a classroom" },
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
