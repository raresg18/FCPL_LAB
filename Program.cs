using System.Text.Json;
using ConsoleApp1GRares;


namespace ConsoleApp1GRares
{
    class Program
    {
        static void Main(string[] args)
        {
            string statName;
            int statValue;
            var pokemonData = PokemonUtils.GetPokemonDataAsync("Pikachu").Result;
            Pokemon myPokemon = JsonSerializer.Deserialize<Pokemon>(pokemonData);
            
            pokemonData = PokemonUtils.GetPokemonDataAsync("Bulbasaur").Result;
            Pokemon myPokemon1 = JsonSerializer.Deserialize<Pokemon>(pokemonData);
            
            Console.WriteLine(myPokemon.name + " " + myPokemon.cries);
            
            
            Sim sim = new Sim();
            sim.TryFindStrongestStat(myPokemon, out statName, out statValue);
            sim.SimulateAttack(ref myPokemon, ref myPokemon1);
            Console.WriteLine(sim.CalculateAverageStat("attack", myPokemon, myPokemon1));
        }

    }
}