using System.ComponentModel.DataAnnotations;

namespace NotesApp.Models
{
    public class Note
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Content { get; set; }
    }
}