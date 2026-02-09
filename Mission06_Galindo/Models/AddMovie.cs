using System.ComponentModel.DataAnnotations;

namespace Mission06_Galindo.Models;

public class AddMovie
{
    // Gets and sets all field from form in AddMovies.cshtml View
    // Indicates which are required, validates correct data.
    
    [Key]
    [Required]
    public int MovieID { get; set; }
    
    [Required(ErrorMessage = "Please enter a category.")]
    public string Category { get; set; }

    [Required(ErrorMessage = "Please enter a title.")]
    public string Title { get; set; }

    [Required(ErrorMessage = "Please enter a year.")]
    public int Year { get; set; }

    [Required(ErrorMessage = "Please enter a director.")]
    public string Director { get; set; }

    [Required(ErrorMessage = "Please enter a rating.")]
    public string Rating { get; set; }
    
    public bool? Edited { get; set; }
    public string? LentTo { get; set; }
    
    [StringLength(25, ErrorMessage = "Notes cannot exceed 25 characters.")]
    public string? Notes { get; set; }
}