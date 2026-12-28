using System.ComponentModel.DataAnnotations;

namespace Parasmani.Models;

public class CourseViewModel
{
    public string Standard { get; set; } = "";
    public string Title { get; set; } = "";
    public string Subjects { get; set; } = "";
    public string Description { get; set; } = "";
    public string Icon { get; set; } = "bi-flask";
}

public class FacultyViewModel
{
    public string Name { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Qualification { get; set; } = "";
    public string Experience { get; set; } = "";
    public string Initials { get; set; } = "";
}

public class ResultHighlightViewModel
{
    public string Name { get; set; } = "";
    public string Achievement { get; set; } = "";
    public string Year { get; set; } = "";
    public string Percentage { get; set; } = "";
    public string ImagePath { get; set; } = "";
    public string Initials { get; set; } = "";
}

public class WeeklyTopperViewModel
{
    public int Rank { get; set; }
    public string Name { get; set; } = "";
    public string Marks { get; set; } = "";
}

public class WeeklyResultGroupViewModel
{
    public string ClassLabel { get; set; } = "";
    public string Subject { get; set; } = "";
    public string TotalMarks { get; set; } = "";
    public List<WeeklyTopperViewModel> Toppers { get; set; } = new();
}

public class StatViewModel
{
    public string Value { get; set; } = "";
    public string Label { get; set; } = "";
    public string Icon { get; set; } = "bi-award";
}

public class ContactMessageViewModel
{
    [Required(ErrorMessage = "Please enter your name")]
    [Display(Name = "Full Name")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Please enter your phone number")]
    [Phone(ErrorMessage = "Please enter a valid phone number")]
    [Display(Name = "Phone Number")]
    public string Phone { get; set; } = "";

    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Please select a standard")]
    public string Standard { get; set; } = "";

    [Display(Name = "Message")]
    public string? Message { get; set; }
}

public class GoogleReviewViewModel
{
    public string ReviewerName { get; set; } = "";
    public int Rating { get; set; } = 5;
    public string RelativeDate { get; set; } = "";
    public string Text { get; set; } = "";
}

public class GalleryPhotoViewModel
{
    public string ImagePath { get; set; } = "";
    public string Title { get; set; } = "";
    public string Caption { get; set; } = "";
    public string AltText { get; set; } = "";
}
