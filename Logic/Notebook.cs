using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Logic
{
    [DataContract]
    public class Notebook
    {
        [DataMember] private List<Unit> units = new List<Unit>();
        [DataMember] private List<Module> modules = new List<Module>();
        [DataMember] private List<Exam> exams = new List<Exam>();
        public Unit[] ListUnits()
        {
            return units.ToArray();
        }
        public void AddUnit(Unit unit)
        {
            units.Add(unit);
        }
        public void RemoveUnit(Unit unit)
        {
            units.Remove(unit);
        }
        public Module[] ListModules()
        {
            return modules.ToArray();
        }
        public void AddModule(string name)
        {
            if (modules.Find((m) => { return m.Name == name; }) == null)
            {
                Module module = new Module();
                module.Name = name;
                modules.Add(module);
            }   
        }
        public Exam[] ListExams()
        {
            return exams.ToArray();
        }
        public void AddExam(Exam exam) => exams.Add(exam);
        public AvgScore[] ComputeScores()
        {
            List<AvgScore> scores = new List<AvgScore>();
            float totalGeneral = 0;
            float totalCoefs = 0;
            foreach (Unit u in units)
            {
                var list = u.ComputeAverages(exams);
                float total = 0, coefs = 0;
                foreach (var e in list)
                {
                    total += e.Average * e.Element.Coef;
                    coefs += e.Element.Coef;
                    scores.Add(e);
                }
                if (coefs != 0)
                {
                    float moyenne = total / coefs;
                    AvgScore avg = new AvgScore(moyenne, u);
                    scores.Add(avg);
                    totalGeneral += moyenne * u.Coef;
                    totalCoefs += u.Coef;
                }
            }
            if (totalCoefs != 0)
            {
                EducationalElement general = new Unit() { Coef = 1, Name = "General" };
                AvgScore final = new AvgScore(totalGeneral / totalCoefs, general);
                scores.Add(final);
            }

            return scores.ToArray();
        }
    }
}
