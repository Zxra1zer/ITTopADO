using System.ComponentModel.DataAnnotations;
using Homework13.Data;

namespace Homework13.Dtos;

public class CreateArticleDto
{
    [Required(ErrorMessage = "Заголовок обязателен")]
    [StringLength(AppDbContext.TitleMaxLength, ErrorMessage = "Заголовок не должен превышать 200 символов")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Текст статьи обязателен")]
    public string Content { get; set; } = string.Empty;

    [Required(ErrorMessage = "Имя автора обязательно")]
    [StringLength(AppDbContext.AuthorMaxLength, ErrorMessage = "Имя автора не должно превышать 100 символов")]
    public string Author { get; set; } = string.Empty;
}
