using System;

namespace BedrockSeedFinder
{
    public static class FortressFinder
    {
        // Fortress 1.18+ constants
        private const int FORTRESS_SALT_116 = 30084232;
        private const int FORTRESS_SPACING_116 = 30;
        private const int FORTRESS_SEPARATION_116 = 26;

        public static bool CheckFortress116(int worldSeed, int targetX, int targetZ, int distance)
        {
            int targetRegX = (targetX >> 4) / FORTRESS_SPACING_116;
            int targetRegZ = (targetZ >> 4) / FORTRESS_SPACING_116;
            int regionRadius = (distance >> 4) / FORTRESS_SPACING_116 + 2;

            for (int regX = targetRegX - regionRadius; regX <= targetRegX + regionRadius; regX++)
            {
                for (int regZ = targetRegZ - regionRadius; regZ <= targetRegZ + regionRadius; regZ++)
                {
                    int regionSeed = regZ * -245998635 + regX * -1724254968 + worldSeed + FORTRESS_SALT_116;
                    BedrockRandom mt = new BedrockRandom(regionSeed);

                    int localX = mt.NextInt(FORTRESS_SEPARATION_116);
                    int localZ = mt.NextInt(FORTRESS_SEPARATION_116);

                    int fortressX = (regX * FORTRESS_SPACING_116 + localX) << 4;
                    int fortressZ = (regZ * FORTRESS_SPACING_116 + localZ) << 4;

                    bool isFortress = mt.NextInt(6) < 2;

                    if (isFortress)
                    {
                        int dx = fortressX - targetX;
                        int dz = fortressZ - targetZ;
                        double dist = Math.Sqrt(dx * dx + dz * dz);

                        if (dist <= distance)
                            return true;
                    }
                }
            }
            return false;
        }
    }
}