using codeRarinProjeto.Context;
using codeRarinProjeto.Domains;
using codeRarinProjeto.Interfaces;
using codeRarinProjeto.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace codeRarinProjeto.Repositories
{
    public class RarinRepository : IRarinRepository
    {
    
        
        private readonly CodeRarinContext _context;

        public RarinRepository(CodeRarinContext context)
        {
            _context = context;
        }

        public async Task<bool> AtualizarAsync(int id, RarinRequestViewModel rarinAtualizado)
        {
            var roupa = await _context.Roupas.Include(r => r.RoupaImagens).FirstOrDefaultAsync(r => r.Id == id);
            if (roupa == null)
                throw new KeyNotFoundException("Roupa não encontrada");

            roupa.Nome = rarinAtualizado.Nome ?? roupa.Nome;
            roupa.Descricao = rarinAtualizado.Descricao;
            roupa.Preco = rarinAtualizado.Preco;
            roupa.Tamanho = rarinAtualizado.Tamanho;

            roupa.Categoria.Clear();

            var categorias = await ObterCategoriasAsync(rarinAtualizado.Categorias);
            foreach (var categoria in categorias)
            {
                roupa.Categoria.Add(categoria);
            }

            if (roupa.RoupaImagens.Any())
            {
                _context.RoupaImagens.RemoveRange(roupa.RoupaImagens);
                roupa.RoupaImagens.Clear(); 
            }
            if (rarinAtualizado.Imagens != null)
            {
                foreach (var imagem in rarinAtualizado.Imagens)
                {
                    roupa.RoupaImagens.Add(new RoupaImagen { 
                    

                        CaminhoImagem = imagem, 
                    
                    });
                }
            }

            await _context.SaveChangesAsync();

            return true;
        }

         
        public async Task<RarinResponseViewModel?> BuscarPorIdAsync(int id)
        {
            var roupa = await _context.Roupas.Include(r => r.Categoria).Include(r => r.RoupaImagens).FirstOrDefaultAsync(r => r.Id == id);

            return roupa == null ? null : MapToResponse(roupa);
        }

        public async Task<RarinResponseViewModel> CadastrarAsync(RarinRequestViewModel rarin)
        {
                              
            var novaRoupa = new Roupa
            {
                Nome = rarin.Nome,
                Descricao = rarin.Descricao,
                Preco = rarin.Preco,
                Tamanho = rarin.Tamanho,    
            };
            novaRoupa.Categoria = await ObterCategoriasAsync(rarin.Categorias);
            novaRoupa.RoupaImagens = rarin.Imagens?.Select(img => new RoupaImagen { CaminhoImagem = img }).ToList() ?? new List<RoupaImagen>();
            _context.Roupas.Add(novaRoupa);
            await _context.SaveChangesAsync();

            return MapToResponse(novaRoupa);
        } 

        public async Task<IEnumerable<RarinResponseViewModel>> ListarTodosAsync()
        {
            var roupas = await _context.Roupas
                .Include(r => r.Categoria)
                .Include(r => r.RoupaImagens)
                .ToListAsync();

            return roupas.Select(MapToResponse);
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var roupa = await _context.Roupas.Include(r => r.Categoria).Include(r => r.RoupaImagens) .FirstOrDefaultAsync(r => r.Id == id);

            if (roupa == null)
                throw new KeyNotFoundException(" Roupa não encontrada");

            if (roupa.RoupaImagens.Any())
                _context.RoupaImagens.RemoveRange(roupa.RoupaImagens);

            if (roupa.Categoria.Any())
                roupa.Categoria.Clear();  
            
            _context.Roupas.Remove(roupa);
            await _context.SaveChangesAsync();

            return true;
        }


        private static RarinResponseViewModel MapToResponse(Roupa roupa)
        {
            return new RarinResponseViewModel
            {
                Id = roupa.Id,
                Nome = roupa.Nome,
                Descricao = roupa.Descricao,
                Preco = roupa.Preco,
                Tamanho = roupa.Tamanho,
                Categoria = roupa.Categoria.Select(c => c.Nome).ToList(),
                Imagens = roupa.RoupaImagens.Select(i => i.CaminhoImagem).ToList(),

            };
        }

        private async Task<List<Categoria>> ObterCategoriasAsync(IEnumerable<string>? categorias)
        {
            var lista = new List<Categoria>(); 
            if (categorias != null) 
                return lista;
            foreach (var nome in categorias
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Select(n => n.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase) 
                
             )
            {
                var categoria = await _context.Categorias
                    .FirstOrDefaultAsync(c => c.Nome == nome);

                if (categoria == null)
                {
                    categoria = new Categoria
                    {
                        Nome = nome,
                    };
                    _context.Categorias .Add(categoria);
                }
                lista.Add(categoria);   

            }
            return lista;   
        }
    }


}

        



