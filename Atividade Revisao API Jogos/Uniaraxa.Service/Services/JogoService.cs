using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;



namespace Uniaraxa.Service.Services
{
        public class JogoService : IJogoService
        { //injecao de dependencia
           private readonly IJogoRepository _jogoRepository;

            public JogoService(IJogoRepository jogoRepository)
            {
                _jogoRepository = jogoRepository;
            }

            public List<Jogo> GetAllJogos()
            {
                return _jogoRepository.GetAllJogos();
            }


            public Jogo? GetByJogoId(int id)
            {
                return _jogoRepository.GetByJogoId(id);
            }
          
            public void AddJogo(Jogo jogo)
            {
            var existente = _jogoRepository.GetByTitulo(jogo.Titulo);

            if (existente != null)
                throw new InvalidOperationException("Já existe um jogo com esse título");
            _jogoRepository.AddJogo(jogo);
            }

            public void UpdateJogo(Jogo jogo)
            {
                var existente = _jogoRepository.GetByTitulo(jogo.Titulo);
            if (existente != null && existente.Id != jogo.Id)
                    throw new InvalidOperationException("Já existe outro jogo com esse título");
            _jogoRepository.UpdateJogo(jogo);
            }
            public void DeleteJogo(int id)
            {
                _jogoRepository.DeleteJogo(id);
            }

           

            public List<Jogo> GetByGender(string genero)
            {
                return _jogoRepository.GetByGender(genero);
            }

          

            public List<Jogo> GetJogosAtivos()
            {
                return _jogoRepository.GetJogosAtivos();
            }


        }
}
