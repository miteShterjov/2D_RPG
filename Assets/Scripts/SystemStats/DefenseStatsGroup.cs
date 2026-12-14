using System;

namespace SystemStats
{
    [Serializable]
    public class DefenseStatsGroup
    {
        public Stat armor;
        public Stat evasion;
        
        public Stat fireResistance;
        public Stat iceResistance;
        public Stat lightningResistance;
    }
}