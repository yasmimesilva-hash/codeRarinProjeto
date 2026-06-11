using System.ComponentModel.DataAnnotations;

namespace codeRarinProjeto.ViewModels
{
    public class RarinRequestViewModel
    {
        [Required(ErrorMessage = "O nome da roupa é obrigatório")]

        public required string Nome { get; set; }

        public string? Descricao { get; set; }
        [ Required(ErrorMessage = " O preço da roupa é obrigatoria")]

        public required decimal Preco { get; set; } 

        public string Tamanho { get; set; }
        [Required (ErrorMessage = "Insira ao menos uma categoria")]

        public required List<string> Categorias { get; set; } = new ();

        public List<string>? Imagens { get; set; } = new ();
    }
}
