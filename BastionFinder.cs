using System;

namespace BedrockSeedFinder
{
    public static class BastionFinder
    {
        // Bastion 1.18+ constants
        private const int BASTION_SALT_116 = 30084232;
        private const int BASTION_SPACING_116 = 30;
        private const int BASTION_SEPARATION_116 = 26;

        public static bool CheckBastion116(int worldSeed, int targetX, int targetZ, int distance, int subType)
        {
            int targetRegX = (targetX >> 4) / BASTION_SPACING_116;
            int targetRegZ = (targetZ >> 4) / BASTION_SPACING_116;
            int regionRadius = (distance >> 4) / BASTION_SPACING_116 + 2;

            for (int regX = targetRegX - regionRadius; regX <= targetRegX + regionRadius; regX++)
            {
                for (int regZ = targetRegZ - regionRadius; regZ <= targetRegZ + regionRadius; regZ++)
                {
                    int regionSeed = regZ * -245998635 + regX * -1724254968 + worldSeed + BASTION_SALT_116;
                    BedrockRandom mt = new BedrockRandom(regionSeed);

                    int localX = mt.NextInt(BASTION_SEPARATION_116);
                    int localZ = mt.NextInt(BASTION_SEPARATION_116);

                    int bastionX = (regX * BASTION_SPACING_116 + localX) << 4;
                    int bastionZ = (regZ * BASTION_SPACING_116 + localZ) << 4;

                    bool isBastion = mt.NextInt(6) >= 2;

                    if (isBastion)
                    {
                        if (subType > 0)
                        {
                            mt.NextInt(4); // rotation
                            int bastionType = mt.NextInt(4);
                            if (subType != bastionType + 1)
                                continue;
                        }

                        int dx = bastionX - targetX;
                        int dz = bastionZ - targetZ;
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