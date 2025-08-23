using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnvisionDnD.Models.Enums
{
    public enum CharacterSpecies
    {
        Unknown = 0,
        Eladrin,
        Human,
        Dwarf,
        Elf,
        Halfling,
        Gnome,
        Dragonborn,
        Tiefling,

        // 2014 PHB options often seen
        HalfElf,
        HalfOrc,

        // Common additions used in many tables
        Orc,
        Goliath,
        Aasimar
    }
}
