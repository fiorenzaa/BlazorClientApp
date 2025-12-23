using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Untuk [Table] dan [Column] jika diperlukan
namespace WebAppMVC.Models
{
  public class Student
  {
    public int Id { get; set; }

    [StringLength(100, ErrorMessage = "Nama tidak boleh lebih dari 100 karakter.")]
    public string Name { get; set; }

    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    public string Email { get; set; }

    [Range(18, 60, ErrorMessage = "Usia harus antara 18 dan 60.")]
    public int Age { get; set; }

    // Navigation
    // public ICollection<Enrollment>? Enrollments { get; set; }
  }
}