using Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestLogic
{
    public class TestNotebook
    {
        [Fact]
        public void TestListUnits()
        {
            Notebook nb = new Notebook();
            var list = nb.ListUnits();
            Assert.NotNull(list);
            Assert.Empty(list);
        }
        [Fact]
        public void TestAddUnit()
        {
            var nb = new Notebook();
            Unit u1 = new Unit();
            u1.Name = "UETest";
            nb.AddUnit(u1);
            var units = nb.ListUnits();
            Assert.Single(units);
            Assert.Same(u1, units.First());
        }
        [Fact]
        public void TestRemoveUnit()
        {
            Notebook nb = new Notebook();
            Unit u1 = new Unit();
            u1.Name = "Test";
            nb.AddUnit(u1);
            nb.RemoveUnit(u1);
            var units = nb.ListUnits();
            Assert.Empty(units);
        }
        [Fact]
        public void TestListModules()
        {
            Notebook nb = new Notebook();
            var list = nb.ListModules();
            Assert.NotNull(list);
            Assert.Empty(list);
        }
    }
}
