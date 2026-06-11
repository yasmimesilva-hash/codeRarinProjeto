namespace codeRarinProjeto.ViewModels
{
    public class RarinResponseViewModel
    {
        public int Id { get; set; } 

        public string Nome { get; set; }  
        
        public string? Descricao { get; set; }  

        public decimal Preco {  get; set; }

        public string Tamanho { get; set; }

        public List<string> Categoria { get; set; } = new();

        public List<string> Imagens { get; set; } = new();
    }
}
