namespace Nomina.Tests;

using Nomina.Datos;
using Nomina.Logica;
using System.Diagnostics;

[TestClass]
public class IntegracionTest
{
    [TestMethod]
    public void CalcularISR_desdeBD_DebeConectarYCalcular()
    {
        string connectionString = "Server=LAPTOP-A1VTOIJ0\\SQLEXPRESS;Database=NominaDB;Encrypt=False;User Id=sa; Password=carobola";

        var repoSQL = new FiscalSQLRepository(connectionString); //Capa de datos
        var repoReal = new FiscalRepository(repoSQL); //Capa de lógica
        var calc = new CalculadoraISR(repoReal); //Clase en la capa de lógica

        decimal sueldoMensualPrueba = 15000;
        decimal resultadoEsperado = 701.41m;

        var obtenido = calc.CalcularImpuestoQuincenal(sueldoMensualPrueba);

        Assert.IsTrue(obtenido > 0, "La base de datos no devoldió registros o el cálculo falló");

        Assert.AreEqual(resultadoEsperado, obtenido,
            "El cálculo falló por diferencia de centavos");
    }

    [TestMethod]
    public void CalcularISR_SueldoNegativo_DebeLanzarExcepcion()
    {
        var mock = new FiscalRepositoryMock();
        var calc = new CalculadoraISR(mock);

        try
        {
            calc.CalcularImpuestoQuincenal(-15000);

            //Si llega aquí, el código no lanzó el error esperado
            Assert.Fail("El sistema permitió un sueldo negativo sin lanzar una excepción");
        }

        catch (ArgumentOutOfRangeException ex) 
        {
            StringAssert.Contains(ex.Message, "negativo"); //Debe lanzar una excepcion de tipo ArgumentOutOfRangeException. Si llega aquí es correcto.
        }
    }

    [TestMethod]
    public void PruebaRendimiento_UnMillonDeCalculos()
    {
        var mock = new FiscalRepositoryMock();
        var calc = new CalculadoraISR(mock);

        var sw = Stopwatch.StartNew(); //Se utiliza para saber cuánto tiempo tarda en ejecutarse un bloque de código

        for (int i = 0; i < 1000000; i++)
        {
            calc.CalcularImpuestoQuincenal(15000);
        }

        sw.Stop();

        Console.WriteLine($"Tiempo para 1,000,000 cálculos: {sw.ElapsedMilliseconds} ms");

        Assert.IsTrue(sw.ElapsedMilliseconds < 5000);
    }

    [TestMethod]
    public void CalcularISR_desdeBD_ConSubsidioDebeConectarYCalcular()
    {
        string connectionString = "Server=LAPTOP-A1VTOIJ0\\SQLEXPRESS;Database=NominaDB;Encrypt=False;User Id=sa; Password=carobola";

        var repoSQL = new FiscalSQLRepository(connectionString); //Capa de datos
        var repoReal = new FiscalRepository(repoSQL); //Capa de lógica
        var calc = new CalculadoraISR(repoReal); //Clase en la capa de lógica

        decimal sueldoMensualPrueba = 3000;
        decimal resultadoEsperado = -190.74m;

        var obtenido = calc.CalcularImpuestoQuincenal(sueldoMensualPrueba);

        //Assert.IsTrue(obtenido > 0, "La base de datos no devolvió registros o el cálculo falló");

        Assert.AreEqual(resultadoEsperado, obtenido,
            "El cálculo falló por diferencia de centavos");
    }
}
