using System;
using System.Collections.Generic;
using System.Text;

namespace simulator_cache
{
    public class Instructiune
    {
        public char TipInstructiune { get; set; }
        public int PcCurent { get; set; }
        public int Target { get; set; }

        public Instructiune() { }

        public Instructiune(char tipInstructiune, int pcCurent, int target)
        {
            TipInstructiune = tipInstructiune;
            PcCurent = pcCurent;
            Target = target;
        }

        public bool EsteAccesMemorie => TipInstructiune == 'L' || TipInstructiune == 'S';

        public override string ToString()
        {
            return "Tip: " + TipInstructiune + ", PC: " + PcCurent + ", Target: " + Target;
        }
    }
}
