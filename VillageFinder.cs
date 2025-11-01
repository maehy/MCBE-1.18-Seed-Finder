using System;

namespace BedrockSeedFinder
{
    public static class VillageFinder
    {
        // Village 1.18+ constants
        private const int VILLAGE_SALT_116 = 10387312;
        private const int VILLAGE_SPACING_116 = 34;
        private const int VILLAGE_SEPARATION_116 = 26;

        public static bool CheckVillage116(int worldSeed, int targetX, int targetZ, int distance)
        {
            int targetRegX = (targetX >> 4) / VILLAGE_SPACING_116;
            int targetRegZ = (targetZ >> 4) / VILLAGE_SPACING_116;
            int regionRadius = (distance >> 4) / VILLAGE_SPACING_116 + 2;

            for (int regX = targetRegX - regionRadius; regX <= targetRegX + regionRadius; regX++)
            {
                for (int regZ = targetRegZ - regionRadius; regZ <= targetRegZ + regionRadius; regZ++)
                {
                    int regionSeed = regZ * -245998635 + regX * -1724254968 + worldSeed + VILLAGE_SALT_116;
                    BedrockRandom mt = new BedrockRandom(regionSeed);

                    int localX = (mt.NextInt(VILLAGE_SEPARATION_116) + mt.NextInt(VILLAGE_SEPARATION_116)) / 2;
                    int localZ = (mt.NextInt(VILLAGE_SEPARATION_116) + mt.NextInt(VILLAGE_SEPARATION_116)) / 2;

                    int villageX = (regX * VILLAGE_SPACING_116 + localX) << 4;
                    int villageZ = (regZ * VILLAGE_SPACING_116 + localZ) << 4;

                    int dx = villageX - targetX;
                    int dz = villageZ - targetZ;
                    double dist = Math.Sqrt(dx * dx + dz * dz);

                    if (dist <= distance)
                        return true;
                }
            }
            return false;
        }

        public static bool CheckVillageAtChunk(int worldSeed, int chunkX, int chunkZ)
        {
            int regX = (int)Math.Floor((double)chunkX / VILLAGE_SPACING_116);
            int regZ = (int)Math.Floor((double)chunkZ / VILLAGE_SPACING_116);

            int regionSeed = regZ * -245998635 + regX * -1724254968 + worldSeed + VILLAGE_SALT_116;
            BedrockRandom mt = new BedrockRandom(regionSeed);

            int localX = (mt.NextInt(VILLAGE_SEPARATION_116) + mt.NextInt(VILLAGE_SEPARATION_116)) / 2;
            int localZ = (mt.NextInt(VILLAGE_SEPARATION_116) + mt.NextInt(VILLAGE_SEPARATION_116)) / 2;

            int villageChunkX = regX * VILLAGE_SPACING_116 + localX;
            int villageChunkZ = regZ * VILLAGE_SPACING_116 + localZ;

            return villageChunkX == chunkX && villageChunkZ == chunkZ;
        }
    }
}