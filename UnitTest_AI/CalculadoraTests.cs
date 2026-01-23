using Microsoft.VisualStudio.TestTools.UnitTesting;
using Calculadora;
using System;

namespace UnitTest_AI
{
    [TestClass]
    public class CalculadoraTests
    {
        // 1. Tests for Sumar method
        [TestMethod]
        public void Sumar_ValoresPositivos_RetornaSumaCorrecta()
        {
            // Arrange
            int a = 5;
            int b = 3;
            int esperado = 8;

            // Act
            int resultado = CalculadoraEjemplo.Sumar(a, b);

            // Assert
            Assert.AreEqual(esperado, resultado);
        }

        [TestMethod]
        public void Sumar_ConCero_RetornaMismoValor()
        {
            // Arrange
            int a = 10;
            int b = 0;
            int esperado = 10;

            // Act
            int resultado = CalculadoraEjemplo.Sumar(a, b);

            // Assert
            Assert.AreEqual(esperado, resultado);
        }

        // 2. Tests for Multiplicar method
        [TestMethod]
        public void Multiplicar_ValoresPositivos_RetornaProductoCorrecto()
        {
            // Arrange
            int a = 4;
            int b = 5;
            int esperado = 20;

            // Act
            int resultado = CalculadoraEjemplo.Multiplicar(a, b);

            // Assert
            Assert.AreEqual(esperado, resultado);
        }

        [TestMethod]
        public void Multiplicar_PorCero_RetornaCero()
        {
            // Arrange
            int a = 10;
            int b = 0;
            int esperado = 0;

            // Act
            int resultado = CalculadoraEjemplo.Multiplicar(a, b);

            // Assert
            Assert.AreEqual(esperado, resultado);
        }

        // 3. Tests for Dividir method
        [TestMethod]
        public void Dividir_NumerosValidos_RetornaResultadoCorrecto()
        {
            // Arrange
            int a = 10;
            int b = 2;
            double esperado = 5;

            // Act
            double resultado = CalculadoraEjemplo.Dividir(a, b);

            // Assert
            Assert.AreEqual(esperado, resultado);
        }

        [TestMethod]
        public void Dividir_PorCero_LanzaExcepcion()
        {
            // Arrange
            int a = 5;
            int b = 0;

            // Act & Assert
            try
            {
                CalculadoraEjemplo.Dividir(a, b);
                Assert.Fail("Se esperaba una excepción DivideByZeroException.");
            }
            catch (DivideByZeroException)
            {
                // Éxito, se lanzó la excepción esperada
            }
        }
    }
}
