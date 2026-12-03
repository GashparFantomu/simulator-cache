using System;
using System.Collections.Generic;
using System.Text;

namespace simulator_cache
{
    public class ParametriSimulare
    {
        public int FetchRate { get; set; } = 4;
        public int IssueRateMax { get; set; } = 2;
        public int InstructionBufferSize { get; set; } = 4;
        public int LatentaHit { get; set; } = 1;
        public int NPenMiss { get; set; } = 10;
        public int NrSetRegistri { get; set; } = 4;

        public int IcBlockSize { get; set; } = 4;
        public int SizeIC { get; set; } = 64;
        public int DcBlockSize { get; set; } = 4;
        public int SizeDC { get; set; } = 64;
        public bool EsteBiport { get; set; } = false;
    }
}