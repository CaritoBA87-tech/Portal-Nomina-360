using Nomina.Logica;

namespace Nomina.Tests;

[TestClass]
public class NominaCalculoTest
{
    /*[TestMethod]
    public void CalcularISR_SueldoMensual_DebeSerExacto()
    {
        //Arrange
        var mock = new FiscalRepositoryMock();
        var calc = new CalculadoraISR(mock);
        //decimal sueldoMensualPrueba = 15000;
        //decimal resultadoEsperado = 701.41m;

        //Act
        var obtenido = calc.CalcularImpuestoQuincenal(sueldoMensualPrueba);

        //Assert
        Assert.AreEqual(resultadoEsperado, obtenido,
            "El cálculo falló por diferencia de centavos");
    }*/

    [TestMethod]
    public void CalcularISR_ConSubsidio()
    {
        //Arrange
        var mock = new FiscalRepositoryMock();
        var calc = new CalculadoraISR(mock);
        decimal sueldoMensualPrueba = 3000;
        decimal resultadoEsperado = -190.74m;

        //Act
        var obtenido = calc.CalcularImpuestoQuincenal(sueldoMensualPrueba);

        //Assert
        Assert.AreEqual(resultadoEsperado, obtenido,
            "El cálculo falló por diferencia de centavos");
    }
}
