using Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestLogic
{
    public class TestAvgScore
    {
        [Fact]
        public void TestName()
        {
            Module m = new Module() { Name = "Test", Coef = 2 };
            AvgScore avg = new AvgScore(10, m);
            Assert.Equal("Test", avg.Element.Name);
            Assert.Equal(10, (double)avg.Average, 3);
        }
        [Fact]
        public void TestComputeUnit()
        {
            Module m1 = new Module() { Name = "Maths", Coef = 2 };
            Module m2 = new Module() { Name = "Info", Coef = 3 };

            Unit u = new Unit() { Name = "UE31", Coef = 5 };
            u.AddModUnit(new ModUnit() { Module = m1 });
            u.AddModUnit(new ModUnit() { Module = m2 });

            List<Exam> exams = new List<Exam>()
            {
                new Exam() { Module = m1, Score = 12, Coef = 1, IsAbsent = false },
                new Exam() { Module = m1, Score = 14, Coef = 2, IsAbsent = false },
                new Exam() { Module = m2, Score = 10, Coef = 1, IsAbsent = false },
                new Exam() { Module = m2, Score = 16, Coef = 2, IsAbsent = false }
            };

            AvgScore[] results = u.ComputeAverages(exams);

            Assert.Equal(13.33, (double)results[0].Average, 2);
            Assert.Equal(14.00, (double)results[1].Average, 2);
            Assert.Equal(13.73, (double)results[2].Average, 2);
        }
    }
}
