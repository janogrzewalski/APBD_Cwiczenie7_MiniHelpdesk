using System.ComponentModel.DataAnnotations;

namespace MiniHelpdesk.ViewModels;

public class CreateTicketViewModel
{
    [Required(ErrorMessage = "Tytuł jest wymagany.")]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Author { get; set; } = "User";

    [Required(ErrorMessage = "Treść pierwszego komentarza jest wymagana.")]
    public string FirstCommentContent { get; set; } = string.Empty;
}