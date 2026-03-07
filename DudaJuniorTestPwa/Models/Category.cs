using System.ComponentModel.DataAnnotations;

namespace DudaJuniorTestPwa.Models;

public class Category
{
    public Category()
    {        
    }
    public Category(int id, string title, string description)
    {
        Id = id;
        Title = title;
        Description = description;
    }
    
    public int Id { get; set; }
    [Required(ErrorMessage = "O título é obrigatório.")]
    public string Title { get; set; } = string.Empty;
    [Required(ErrorMessage = "A descrição é obrigatória.")]
    public string Description { get; set; } = string.Empty;
}