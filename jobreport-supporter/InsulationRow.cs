namespace LoopImpedanceGenerator
{
    public class InsulationRow
    {
        public int Number { get; set; }
        public int SetNumber { get; set; }
        public string? Phase { get; set; }  // Для однофазного режима: "A", "B", "C"
        public string? CableName { get; set; }

        // Трёхфазные цепи (между фазами)
        public double AB { get; set; } = -1;
        public double BC { get; set; } = -1;
        public double CA { get; set; } = -1;

        // Цепи фаза-нейтраль
        public double AN { get; set; } = -1;
        public double BN { get; set; } = -1;
        public double CN { get; set; } = -1;

        // Цепи фаза-земля
        public double APE { get; set; } = -1;
        public double BPE { get; set; } = -1;
        public double CPE { get; set; } = -1;

        // Цепь нейтраль-земля
        public double NPE { get; set; } = -1;
    }
}