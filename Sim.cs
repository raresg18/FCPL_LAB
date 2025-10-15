namespace ConsoleApp1GRares;

public class Sim : IBattleSimulator
{
    public bool TryFindStrongestStat(Pokemon pokemon, out string statName, out int statValue)
    {
        statValue = 0;
        statName = null;
        foreach (var pokemonStat in pokemon.stats)
        {
            if (pokemonStat.base_stat > statValue)
            {
                statValue = (int)pokemonStat.base_stat;
                statName = pokemonStat.stat.name;
            }
        }
        Console.WriteLine(statValue);
        return statValue > 1;
    }

    public void SimulateAttack(ref Pokemon attacker, ref Pokemon defender)
    {
        var aValue = -1;
        var dValue = -1;

        foreach (var aStat in attacker.stats)
        {
            if (aStat.stat.name.Equals("attack"))
            {
                aValue = (int)aStat.base_stat;
            }
        }
        
        foreach (var dStat in defender.stats)
        {
            if (dStat.stat.name.Equals("defense"))
            {
                dValue = (int)dStat.base_stat;
            }
        }
       
        var damage = aValue - dValue;

        foreach (var dStat in defender.stats)
        {
            if (dStat.stat.name.Equals("hp"))
            {   Console.WriteLine($"HP:{dStat.base_stat}  damage:{damage}");
                dStat.base_stat = (uint)(dStat.base_stat - damage);
                Console.WriteLine($"HP:{dStat.base_stat}");
            }
        }
    }

    public double CalculateAverageStat(string statName, params Pokemon[] pokemonTeam)
    {
        var Value = 0;
        int nr = 0;
        foreach (var pokemon in pokemonTeam)
        {
            foreach (var pStat in pokemon.stats)
            {
                if (pStat.stat.name.Equals(statName))
                {
                    Value += (int)pStat.base_stat;
                    nr++;
                }
            }
        }
        return Value / nr;
    }
}