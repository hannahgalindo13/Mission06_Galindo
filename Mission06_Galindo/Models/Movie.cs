using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission06_Galindo.Models;

public class Movie
{
    // Gets and sets all field from form in AddMovies.cshtml View
    // Indicates which are required, validates correct data.
    
    [Key]
    [Required]
    public int MovieId { get; set; }
    
    [ForeignKey("CategoryId")] //Sets foreign key from Movie model
    public int? CategoryId { get; set; }
    public Category? CategoryName { get; set; }

    [Required(ErrorMessage = "Please enter a title.")]
    public string Title { get; set; }

    [Range(1888, 2026, ErrorMessage = "Please enter a valid year.")]
    public int Year { get; set; }

    public string? Director { get; set; }

    public string? Rating { get; set; }
    
    [Required(ErrorMessage = "Please enter if movie was edited.")]
    public bool? Edited { get; set; }
    
    public string? LentTo { get; set; }
    
    [Required(ErrorMessage = "Please enter if movie was copied to Plex.")]
    public bool? CopiedToPlex { get; set; }
    
    [StringLength(25, ErrorMessage = "Notes cannot exceed 25 characters.")]
    public string? Notes { get; set; }
}