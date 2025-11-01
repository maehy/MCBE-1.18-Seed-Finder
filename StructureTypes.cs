namespace BedrockSeedFinder
{
    public enum StructureType
    {
        Village = 1,
        Stronghold = 2,
        Bastion = 3,
        NetherFortress = 4,
        RuinedPortal = 5
    }

    public class StructureCondition
    {
        public StructureType Type { get; set; }
        public int X { get; set; }
        public int Z { get; set; }
        public int Distance { get; set; }
        public int StructureSubType { get; set; }

        public StructureCondition(StructureType type, int x, int z, int distance, int subType = 0)
        {
            Type = type;
            X = x;
            Z = z;
            Distance = distance;
            StructureSubType = subType;
        }
    }
}