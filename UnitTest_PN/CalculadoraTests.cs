using Microsoft.VisualStudio.TestTools.UnitTesting;
using Calculadora;

namespace UnitTest_PN
{
    /// <summary>
    /// Clase de pruebas unitarias para la calculadora.
    /// Autor: PN
    /// Pruebas para los métodos: Sumar, Multiplicar y Dividir
    /// Patrón utilizado: AAA (Arrange, Act, Assert)
    /// </summary>
    [TestClass]
    public sealed class CalculadoraTests
    {
        #region Tests para el método Sumar

        /// <summary>
        /// Test de éxito para el método Sumar.
        /// Verifica que la suma de dos números positivos devuelve el resultado correcto.
        /// </summary>
        [TestMethod]
        public void Sumar_DosNumerosPositivos_RetornaSumaCorrecta()
        {
            // Arrange: Inicializar las variables con valores positivos
            // Se eligen dos números positivos para verificar el caso más común de uso
            int numero1 = 15;
            int numero2 = 25;
            int resultadoEsperado = 40;

            // Act: Invocar el método Sumar con los valores establecidos
            int resultadoObtenido = CalculadoraEjemplo.Sumar(numero1, numero2);

            // Assert: Verificar que el resultado obtenido coincide con el esperado
            Assert.AreEqual(resultadoEsperado, resultadoObtenido, 
                "La suma de 15 + 25 debería ser 40");
        }

        /// <summary>
        /// Test de caso límite para el método Sumar.
        /// Verifica el comportamiento con números negativos.
        /// </summary>
        [TestMethod]
        public void Sumar_NumerosNegativos_RetornaSumaCorrecta()
        {
            // Arrange: Inicializar las variables con valores negativos
            // Este caso prueba que la suma funciona correctamente con números negativos
            int numero1 = -10;
            int numero2 = -5;
            int resultadoEsperado = -15;

            // Act: Invocar el método Sumar con valores negativos
            int resultadoObtenido = CalculadoraEjemplo.Sumar(numero1, numero2);

            // Assert: Verificar que la suma de negativos es correcta
            Assert.AreEqual(resultadoEsperado, resultadoObtenido,
                "La suma de -10 + (-5) debería ser -15");
        }

        #endregion

        #region Tests para el método Multiplicar

        /// <summary>
        /// Test de éxito para el método Multiplicar.
        /// Verifica que la multiplicación de dos números positivos devuelve el resultado correcto.
        /// </summary>
        [TestMethod]
        public void Multiplicar_DosNumerosPositivos_RetornaProductoCorrecto()
        {
            // Arrange: Inicializar las variables con valores positivos
            // Se eligen valores que produzcan un resultado fácil de verificar
            int factor1 = 7;
            int factor2 = 8;
            int resultadoEsperado = 56;

            // Act: Invocar el método Multiplicar con los valores establecidos
            int resultadoObtenido = CalculadoraEjemplo.Multiplicar(factor1, factor2);

            // Assert: Verificar que el producto obtenido coincide con el esperado
            Assert.AreEqual(resultadoEsperado, resultadoObtenido,
                "La multiplicación de 7 * 8 debería ser 56");
        }

        /// <summary>
        /// Test de caso límite para el método Multiplicar.
        /// Verifica el comportamiento cuando uno de los factores es cero.
        /// </summary>
        [TestMethod]
        public void Multiplicar_UnFactorEsCero_RetornaCero()
        {
            // Arrange: Inicializar las variables donde un factor es cero
            // Este es un caso límite importante: cualquier número multiplicado por cero es cero
            int factor1 = 12345;
            int factor2 = 0;
            int resultadoEsperado = 0;

            // Act: Invocar el método Multiplicar con un factor cero
            int resultadoObtenido = CalculadoraEjemplo.Multiplicar(factor1, factor2);

            // Assert: Verificar que el resultado es cero
            Assert.AreEqual(resultadoEsperado, resultadoObtenido,
                "Cualquier número multiplicado por 0 debería ser 0");
        }

        #endregion

        #region Tests para el método Dividir

        /// <summary>
        /// Test de éxito para el método Dividir.
        /// Verifica que la división de dos números devuelve el resultado correcto.
        /// </summary>
        [TestMethod]
        public void Dividir_DosNumerosValidos_RetornaCocienteCorrecto()
        {
            // Arrange: Inicializar las variables con valores que producen división exacta
            // Se eligen valores donde la división es exacta para facilitar la verificación
            int dividendo = 20;
            int divisor = 4;
            double resultadoEsperado = 5.0;

            // Act: Invocar el método Dividir con los valores establecidos
            double resultadoObtenido = CalculadoraEjemplo.Dividir(dividendo, divisor);

            // Assert: Verificar que el cociente obtenido coincide con el esperado
            Assert.AreEqual(resultadoEsperado, resultadoObtenido,
                "La división de 20 / 4 debería ser 5");
        }

        /// <summary>
        /// Test de caso de fallo para el método Dividir.
        /// Verifica que la división por cero lanza una excepción DivideByZeroException.
        /// Este es un caso crítico que debe manejarse correctamente.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void Dividir_DivisorEsCero_LanzaExcepcion()
        {
            // Arrange: Inicializar las variables con divisor igual a cero
            // La división por cero es matemáticamente indefinida y debe lanzar excepción
            int dividendo = 10;
            int divisor = 0;

            // Act: Invocar el método Dividir con divisor cero
            // Esto debería lanzar una DivideByZeroException
            double resultado = CalculadoraEjemplo.Dividir(dividendo, divisor);

            // Assert: El atributo [ExpectedException] verifica que se lanza la excepción
            // Si no se lanza la excepción, el test fallará
        }

        #endregion
    }
}
