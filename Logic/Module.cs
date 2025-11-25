using System.Collections.Generic;
using System.Linq;

namespace Logic
{
    public class Module : EducationalElement
    {
        public override string ToString()
        {
            return Name;
        }
        public AvgScore ComputeAverage(IEnumerable<Exam> exams)
        {
            var relevantExams = exams.Where(e => e.Module == this && !e.IsAbsent).ToList();

            if (relevantExams.Count == 0)
                return new AvgScore(0, this);

            float total = relevantExams.Sum(e => e.Score * e.Coef);
            float coefSum = relevantExams.Sum(e => e.Coef);

            float average = coefSum > 0 ? total / coefSum : 0;

            return new AvgScore(average, this);
        }
    }
}