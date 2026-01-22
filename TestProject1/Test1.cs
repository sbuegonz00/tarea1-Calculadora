using Microsoft.VisualStudio.TestTools.UnitTesting;
using Calculadora;
namespace TestProject1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            int sumando1 = 5;
            int sumando2 = 10;

            int resultadoEsperado = calculadoraEjemplo.Suma(sumando1, sumando2);

            Assert.AreEqual(15, resultadoEsperado);
        }
    }
}
