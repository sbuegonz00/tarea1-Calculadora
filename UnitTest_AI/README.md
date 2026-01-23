# Pruebas Unitarias para Calculadora

Este proyecto contiene pruebas unitarias para validar la lógica de negocio de la clase `CalculadoraEjemplo` del proyecto `Calculadora`.

## Métodos Seleccionados

Se han seleccionado los siguientes 3 métodos para su validación:

1.  **Sumar(int a, int b)**: Realiza la suma de dos números enteros.
2.  **Multiplicar(int a, int b)**: Realiza la multiplicación de dos números enteros.
3.  **Dividir(int a, int b)**: Realiza la división de dos números enteros y devuelve un resultado `double`.

## Descripción de las Pruebas

Para cada método, se han implementado dos casos de prueba siguiendo el patrón AAA (Arrange, Act, Assert).

### 1. Pruebas para Sumar

*   **Caso de Éxito (`Sumar_ValoresPositivos_RetornaSumaCorrecta`)**:
    *   **Arrange**: Se definen dos números positivos (5 y 3).
    *   **Act**: Se invoca el método `Sumar`.
    *   **Assert**: Se verifica que el resultado sea 8.
*   **Caso Límite (`Sumar_ConCero_RetornaMismoValor`)**:
    *   **Arrange**: Se define un número (10) y el cero (0).
    *   **Act**: Se invoca el método `Sumar`.
    *   **Assert**: Se verifica que el resultado sea igual al primer número (10), comprobando la identidad aditiva.

### 2. Pruebas para Multiplicar

*   **Caso de Éxito (`Multiplicar_ValoresPositivos_RetornaProductoCorrecto`)**:
    *   **Arrange**: Se definen dos números (4 y 5).
    *   **Act**: Se invoca el método `Multiplicar`.
    *   **Assert**: Se verifica que el resultado sea 20.
*   **Caso Límite (`Multiplicar_PorCero_RetornaCero`)**:
    *   **Arrange**: Se define un número (10) y el cero (0).
    *   **Act**: Se invoca el método `Multiplicar`.
    *   **Assert**: Se verifica que el resultado sea 0, comprobando la propiedad absorbente del cero.

### 3. Pruebas para Dividir

*   **Caso de Éxito (`Dividir_NumerosValidos_RetornaResultadoCorrecto`)**:
    *   **Arrange**: Se definen un dividendo (10) y un divisor (2).
    *   **Act**: Se invoca el método `Dividir`.
    *   **Assert**: Se verifica que el resultado sea 5.
*   **Caso de Fallo (`Dividir_PorCero_LanzaExcepcion`)**:
    *   **Arrange**: Se definen un dividendo (5) y un divisor (0).
    *   **Act & Assert**: Se invoca el método `Dividir` dentro de un bloque `try-catch` y se verifica que se lance una excepción `DivideByZeroException`, confirmando que el sistema maneja correctamente el error de división por cero.
