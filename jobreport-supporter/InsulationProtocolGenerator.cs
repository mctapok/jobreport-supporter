using System;
using System.Collections.Generic;

namespace LoopImpedanceGenerator
{
    public class InsulationProtocolGenerator
    {
        private Random random = new Random();

        public List<InsulationRow> GenerateProtocol(double minResistance, double maxResistance,
            int rowsPerSet, int setsCount, double deviationPercent, bool isThreePhase, string order)
        {
            var results = new List<InsulationRow>();
            int globalCounter = 1;

            if (isThreePhase)
            {
                // ========== ТРЁХФАЗНЫЙ РЕЖИМ ==========
                // Все 10 цепей в одной строке
                string[] circuits = GetCircuitsOrder(order, true);

                for (int setNum = 1; setNum <= setsCount; setNum++)
                {
                    for (int row = 1; row <= rowsPerSet; row++)
                    {
                        double baseResistance = minResistance + random.NextDouble() * (maxResistance - minResistance);

                        var insulationRow = new InsulationRow { Number = globalCounter++, SetNumber = setNum };

                        foreach (string circuit in circuits)
                        {
                            double resistance = GenerateCloseValue(baseResistance, deviationPercent, minResistance, maxResistance);
                            SetCircuitValue(insulationRow, circuit, Math.Round(resistance, 2));
                        }

                        results.Add(insulationRow);
                    }
                }
            }
            else
            {
                // ========== ОДНОФАЗНЫЙ РЕЖИМ ==========
                // Как в петле: сначала все строки для фазы A, потом B, потом C
                // В каждой строке заполнены только столбцы соответствующей фазы + N-PE

                char[] phases = GetPhaseOrder(order); // Порядок фаз: A,B,C или A,C,B и т.д.

                for (int setNum = 1; setNum <= setsCount; setNum++)
                {
                    foreach (char phase in phases)
                    {
                        for (int row = 1; row <= rowsPerSet; row++)
                        {
                            // Базовое сопротивление для этой строки
                            double baseResistance = minResistance + random.NextDouble() * (maxResistance - minResistance);

                            // Генерируем 3 значения, близких к базовому:
                            // - сопротивление между фазой и нейтралью (X-N)
                            // - сопротивление между фазой и землёй (X-PE)
                            // - сопротивление между нейтралью и землёй (N-PE)
                            double resistancePhaseToN = GenerateCloseValue(baseResistance, deviationPercent, minResistance, maxResistance);
                            double resistancePhaseToPE = GenerateCloseValue(baseResistance, deviationPercent, minResistance, maxResistance);
                            double resistanceNToPE = GenerateCloseValue(baseResistance, deviationPercent, minResistance, maxResistance);

                            var insulationRow = new InsulationRow
                            {
                                Number = globalCounter++,
                                SetNumber = setNum,
                                Phase = phase.ToString()  // Запоминаем фазу для отображения
                            };

                            // Заполняем только столбцы текущей фазы + N-PE
                            switch (phase)
                            {
                                case 'A':
                                    insulationRow.AN = Math.Round(resistancePhaseToN, 2);
                                    insulationRow.APE = Math.Round(resistancePhaseToPE, 2);
                                    break;
                                case 'B':
                                    insulationRow.BN = Math.Round(resistancePhaseToN, 2);
                                    insulationRow.BPE = Math.Round(resistancePhaseToPE, 2);
                                    break;
                                case 'C':
                                    insulationRow.CN = Math.Round(resistancePhaseToN, 2);
                                    insulationRow.CPE = Math.Round(resistancePhaseToPE, 2);
                                    break;
                            }
                            // N-PE заполняется для ВСЕХ строк (общая цепь)
                            insulationRow.NPE = Math.Round(resistanceNToPE, 2);

                            results.Add(insulationRow);
                        }
                    }
                }
            }

            return results;
        }

        // Порядок фаз для однофазного режима (как в петле)
        private char[] GetPhaseOrder(string order)
        {
            if (order.Contains("A → B → C")) return new char[] { 'A', 'B', 'C' };
            if (order.Contains("A → C → B")) return new char[] { 'A', 'C', 'B' };
            if (order.Contains("B → A → C")) return new char[] { 'B', 'A', 'C' };
            if (order.Contains("B → C → A")) return new char[] { 'B', 'C', 'A' };
            if (order.Contains("C → A → B")) return new char[] { 'C', 'A', 'B' };
            if (order.Contains("C → B → A")) return new char[] { 'C', 'B', 'A' };
            return new char[] { 'A', 'B', 'C' };
        }

        // Порядок цепей для трёхфазного режима
        private string[] GetCircuitsOrder(string order, bool isThreePhase)
        {
            if (isThreePhase)
            {
                if (order.Contains("A-B → B-C → C-A → A-N → B-N → C-N → A-PE → B-PE → C-PE → N-PE"))
                    return new string[] { "AB", "BC", "CA", "AN", "BN", "CN", "APE", "BPE", "CPE", "NPE" };
                if (order.Contains("A-N → B-N → C-N → A-PE → B-PE → C-PE → N-PE → A-B → B-C → C-A"))
                    return new string[] { "AN", "BN", "CN", "APE", "BPE", "CPE", "NPE", "AB", "BC", "CA" };
                if (order.Contains("A-PE → B-PE → C-PE → N-PE → A-N → B-N → C-N → A-B → B-C → C-A"))
                    return new string[] { "APE", "BPE", "CPE", "NPE", "AN", "BN", "CN", "AB", "BC", "CA" };
                return new string[] { "AB", "BC", "CA", "AN", "BN", "CN", "APE", "BPE", "CPE", "NPE" };
            }
            return new string[] { }; // Для однофазного не используется
        }

        private void SetCircuitValue(InsulationRow row, string circuit, double value)
        {
            switch (circuit)
            {
                case "AB": row.AB = value; break;
                case "BC": row.BC = value; break;
                case "CA": row.CA = value; break;
                case "AN": row.AN = value; break;
                case "BN": row.BN = value; break;
                case "CN": row.CN = value; break;
                case "APE": row.APE = value; break;
                case "BPE": row.BPE = value; break;
                case "CPE": row.CPE = value; break;
                case "NPE": row.NPE = value; break;
            }
        }

        private double GenerateCloseValue(double baseValue, double deviationPercent, double minLimit, double maxLimit)
        {
            double minDeviation = baseValue * (1 - deviationPercent);
            double maxDeviation = baseValue * (1 + deviationPercent);
            double finalMin = Math.Max(minLimit, minDeviation);
            double finalMax = Math.Min(maxLimit, maxDeviation);

            if (finalMax <= finalMin) return baseValue;
            return finalMin + random.NextDouble() * (finalMax - finalMin);
        }
    }
}