using Microsoft.VisualStudio.TestTools.UnitTesting;
using Calculadora;
namespace UnitTestProject1
    //Salvador Bueno González
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            //Arrange: inicializar variables y objetos necesarios para la prueba
            int sumando1 = 5;
            int sumando2 = 10;

            //Act: invocar el método o funcionalidad a probar   
            int resultadoEsperado = CalculadoraEjemplo.Restar(sumando1, sumando2);

            //Assert: verificar que el resultado obtenido es el esperado
            Assert.AreEqual(20, resultadoEsperado);
        }
    }
}
