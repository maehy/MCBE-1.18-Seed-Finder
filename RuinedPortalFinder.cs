using System;

namespace BedrockSeedFinder
{
    public static class RuinedPortalFinder
    {
        // Ruined Portal constants (Overworld)
        private const int RUINED_PORTAL_SALT = 40552231;
        private const int RUINED_PORTAL_SPACING = 40;
        private const int RUINED_PORTAL_SEPARATION = 25;

        public static bool CheckRuinedPortal(int worldSeed, int targetX, int targetZ, int distance, int subType)
        {
            int targetRegX = (targetX >> 4) / RUINED_PORTAL_SPACING;
            int targetRegZ = (targetZ >> 4) / RUINED_PORTAL_SPACING;
            int regionRadius = (distance >> 4) / RUINED_PORTAL_SPACING + 2;

            for (int regX = targetRegX - regionRadius; regX <= targetRegX + regionRadius; regX++)
            {
                for (int regZ = targetRegZ - regionRadius; regZ <= targetRegZ + regionRadius; regZ++)
                {
                    int regionSeed = regZ * -245998635 + regX * -1724254968 + worldSeed + RUINED_PORTAL_SALT;
                    BedrockRandom mt = new BedrockRandom(regionSeed);

                    // Linear distribution
                    int localX = mt.NextInt(RUINED_PORTAL_SEPARATION);
                    int localZ = mt.NextInt(RUINED_PORTAL_SEPARATION);

                    int portalX = (regX * RUINED_PORTAL_SPACING + localX) << 4;
                    int portalZ = (regZ * RUINED_PORTAL_SPACING + localZ) << 4;

                    // Get chunk seed for portal generation
                    int chunkX = portalX >> 4;
                    int chunkZ = portalZ >> 4;
                    int chunkSeed = ChunkGenerateRnd(worldSeed, chunkX, chunkZ);
                    BedrockRandom chunkMt = new BedrockRandom(chunkSeed);

                    // Check portal properties
                    bool underground = chunkMt.NextFloat() < 0.5f;
                    chunkMt.NextFloat(); // airpocket
                    int rotation = chunkMt.NextInt(4);
                    bool mirror = 0.5f <= chunkMt.NextFloat();
                    bool giant = chunkMt.NextFloat() < 0.05f;
                    int variant;

                    if (giant)
                    {
                        variant = chunkMt.NextInt(3) + 1; // giant_portal_1..3
                    }
                    else
                    {
                        variant = chunkMt.NextInt(10) + 1; // portal_1..10
                    }

                    // Filter by subType if specified
                    // subType: 1=underground, 2=surface, 3=giant, 4=normal
                    if (subType > 0)
                    {
                        if (subType == 1 && !underground) continue;
                        if (subType == 2 && underground) continue;
                        if (subType == 3 && !giant) continue;
                        if (subType == 4 && giant) continue;
                    }

                    int dx = portalX - targetX;
                    int dz = portalZ - targetZ;
                    double dist = Math.Sqrt(dx * dx + dz * dz);

                    if (dist <= distance)
                        return true;
                }
            }
            return false;
        }

        private static int ChunkGenerateRnd(int worldSeed, int chunkX, int chunkZ)
        {
            BedrockRandom mt = new BedrockRandom(worldSeed);
            int xMul = mt.NextInt() | 1;
            int zMul = mt.NextInt() | 1;
            return (chunkX * xMul + chunkZ * zMul) ^ worldSeed;
        }
    }
}