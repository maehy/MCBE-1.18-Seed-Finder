using System;

namespace BedrockSeedFinder
{
    // BedrockRandom - Mersenne Twister implementation
    public class BedrockRandom
    {
        private const int N = 624;
        private const int M = 397;
        private const uint MATRIX_A = 0x9908b0df;
        private const uint UPPER_MASK = 0x80000000;
        private const uint LOWER_MASK = 0x7fffffff;

        private int seed;
        private uint[] mt = new uint[N];
        private int mti;
        private int mtiFast;

        public BedrockRandom(int worldSeed)
        {
            SetSeed(worldSeed);
        }

        public void SetSeed(int worldSeed)
        {
            this.seed = worldSeed;
            this.mti = N + 1;
            InitGenRandFast(worldSeed);
        }

        private void InitGenRandFast(int initialValue)
        {
            this.mt[0] = (uint)initialValue;
            for (this.mtiFast = 1; this.mtiFast <= M; this.mtiFast++)
            {
                this.mt[this.mtiFast] = (uint)(1812433253 *
                    ((this.mt[this.mtiFast - 1] >> 30) ^ this.mt[this.mtiFast - 1]) +
                    this.mtiFast);
            }
            this.mti = N;
        }

        private void InitGenRand(int initialValue)
        {
            this.mt[0] = (uint)initialValue;
            for (this.mti = 1; this.mti < N; this.mti++)
            {
                this.mt[mti] = (uint)(1812433253 *
                    ((this.mt[this.mti - 1] >> 30) ^ this.mt[this.mti - 1]) +
                    this.mti);
            }
            this.mtiFast = N;
        }

        public int GenRandInt32()
        {
            if (this.mti == N)
            {
                this.mti = 0;
            }
            else if (this.mti > N)
            {
                InitGenRand(5489);
                this.mti = 0;
            }

            if (this.mti >= N - M)
            {
                if (this.mti >= N - 1)
                {
                    this.mt[N - 1] = (uint)((this.mt[0] & 1) != 0 ? MATRIX_A : 0) ^
                        ((this.mt[0] & LOWER_MASK | this.mt[N - 1] & UPPER_MASK) >> 1) ^
                        this.mt[M - 1];
                }
                else
                {
                    this.mt[this.mti] = (uint)((this.mt[this.mti + 1] & 1) != 0 ? MATRIX_A : 0) ^
                        ((this.mt[this.mti + 1] & LOWER_MASK | this.mt[this.mti] & UPPER_MASK) >> 1) ^
                        this.mt[this.mti - (N - M)];
                }
            }
            else
            {
                this.mt[this.mti] = (uint)((this.mt[this.mti + 1] & 1) != 0 ? MATRIX_A : 0) ^
                    ((this.mt[this.mti + 1] & LOWER_MASK | this.mt[this.mti] & UPPER_MASK) >> 1) ^
                    this.mt[this.mti + M];

                if (this.mtiFast < N)
                {
                    this.mt[this.mtiFast] = (uint)(1812433253 *
                        ((this.mt[this.mtiFast - 1] >> 30) ^ this.mt[this.mtiFast - 1]) +
                        this.mtiFast);
                    this.mtiFast++;
                }
            }

            uint ret = this.mt[this.mti++];
            ret = ((ret ^ (ret >> 11)) << 7) & 0x9d2c5680 ^ ret ^ (ret >> 11);
            ret = (ret << 15) & 0xefc60000 ^ ret ^ (((ret << 15) & 0xefc60000 ^ ret) >> 18);
            return (int)ret;
        }

        public int NextInt()
        {
            return (int)((uint)GenRandInt32() >> 1);
        }

        public int NextInt(int bound)
        {
            if (bound > 0)
            {
                uint val = (uint)GenRandInt32();
                return (int)(val % (uint)bound);
            }
            return 0;
        }

        public int NextInt(int min, int max)
        {
            if (max <= min)
                return min;
            return min + NextInt(max - min);
        }

        public float NextFloat()
        {
            return (float)((uint)GenRandInt32() * (1.0 / (1L << 32)));
        }
    }
}