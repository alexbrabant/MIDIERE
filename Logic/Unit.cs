using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Logic
{
    [DataContract]
    public class Unit : EducationalElement
    {
        [DataMember] private List<ModUnit> modUnits = new List<ModUnit>();
        public ModUnit[] ListModUnits()
        {
            return modUnits.ToArray();
        }
        public void AddModUnit(ModUnit r)
        {
            modUnits.Add(r);
        }
        public void RemoveModUnit(ModUnit r)
        {
            modUnits.Remove(r);
        }        
        public AvgScore[] ComputeAverages(IEnumerable<Exam> exams)
        {
            List<AvgScore> avgScores = new List<AvgScore>();

            foreach (var mu in modUnits)
            {
                if (mu.Module != null)
                {
                    AvgScore moduleAvg = mu.Module.ComputeAverage(exams);
                    avgScores.Add(moduleAvg);
                }
            }

            float total = avgScores.Sum(a => a.Average * a.Element.Coef);
            float coefSum = avgScores.Sum(a => a.Element.Coef);

            float unitAverage = coefSum > 0 ? total / coefSum : 0;

            avgScores.Add(new AvgScore(unitAverage, this));

            return avgScores.ToArray();
        }
    }
}
