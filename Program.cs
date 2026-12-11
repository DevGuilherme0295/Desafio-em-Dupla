using System;
using System.Collections.Generic;
using Desafio_em_Dupla;

// APRESENTAÇÃO DO JOGO
Console.WriteLine("==============================================");
Console.WriteLine( "       A LENDA DO HEROI"       );
Console.WriteLine("==============================================");
Console.WriteLine("Um terrível monstro está destruindo o reino");
Console.WriteLine("e espalhando o medo por toda parte.");
Console.WriteLine(" Você é o último herói capaz de enfrentá-lo!");
Console.WriteLine("Prepare-se para a batalha:");
Console.WriteLine("o destino do reino está em suas mãos!");
Console.WriteLine("==============================================");

//DADOS DO MONSTRO
Personagem personagem1 = new Personagem();

//DADOS DO JOGADOR
Console.WriteLine("Seja bem vindo, heroi! Qual o seu nome?");
string nome = Console.ReadLine();
Console.WriteLine($"{nome}, mate o monstro de salve o reino.");

Personagem personagem2 = new Personagem(nome);
Console.WriteLine($"Pressione Enter...");
Console.ReadLine();

Console.WriteLine($"Sua vez de atacar {nome}");
Console.Write($"1 - Ataque | 2 - Poção? ");

string ataque = Console.ReadLine();

if(int.TryParse(ataque, out int numero))
{
    if(numero == 1)
    {
        int ataqueR = personagem2.Atacar();
        personagem1.Vida = personagem1.Vida - ataqueR;
        Console.WriteLine($"Seu ataque deu {ataqueR} de dano.");
        Console.WriteLine($"A vida do {personagem1.Nome} é: {personagem1.Vida}");
    }
    else if(numero == 2)
    {
        int cura = personagem2.UsarPocao();
        personagem2.Vida = personagem2.Vida + cura;
        Console.WriteLine($"Você se curou {cura} de vida.");
        Console.WriteLine($"Sua vida é: {personagem2.Vida}");
    }
    else
    {
        Console.WriteLine($"Digite 1 ou 2");
    }
}
else
{
    Console.WriteLine($"Digite um inteiro. (1 ou 2)");
}

