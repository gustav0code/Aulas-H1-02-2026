using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces
{
    public interface IJogoRepository
    {
        public List<Jogo> GetAllJogos();
        public Jogo? GetByJogoId(int id); 
        public void AddJogo(Jogo jogo);
        public void UpdateJogo(Jogo jogo);
        public void DeleteJogo(int id);
        public List<Jogo> GetByGender(string genero);
        public List<Jogo> GetJogosAtivos();
        public Jogo? GetByTitulo(string titulo);

    }
}
