using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Desafio_em_Dupla
{
    public class Personagem
    {
        public string Nome = "Montro";
        public int Vida = 100;
        public int Ataque;
        public List<int> Pocao = new List<int> {5, 25, 35}; 

        public Personagem()
        {
            Random random = new Random();
            Ataque = random.Next(1,51);
        }

        public Personagem(string nome)
        {
            Nome = nome;
            Random random = new Random();
            Ataque = random.Next(1,51);
        }

        public int Atacar()
        {
            return Ataque;
        }

        public int UsarPocao()
        {
            int indice = Random.Shared.Next(Pocao.Count());
            Vida = Vida + Pocao[indice];
            return Vida;
        }
        
    }
}