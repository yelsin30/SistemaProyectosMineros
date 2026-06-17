using Microsoft.VisualStudio.TestTools.UnitTesting;
using SistemaProyectosMineros;

[TestClass]
public class CarteraServiceTests
{
    [TestMethod]
    public void TotalInversion_DebeRetornarSumaCorrecta()
    {
        var service = new CarteraService();
        service.AgregarProyecto(new ProyectoMinero("Reposición Ferrobamba", 1753, "Nuevo"));
        service.AgregarProyecto(new ProyectoMinero("Coimolache Sulfuros", 598, "Nuevo"));

        double total = service.TotalInversion();

        Assert.AreEqual(2351, total);
    }

    [TestMethod]
    public void EsGranProyecto_DebeRetornarTrueSiInversionMayorIgual500()
    {
        var p = new ProyectoMinero("Mina Justa Subterránea", 500, "Nuevo");
        Assert.IsTrue(p.EsGranProyecto());
    }

    [TestMethod]
    public void EsGranProyecto_DebeRetornarFalseSiInversionMenor500()
    {
        var p = new ProyectoMinero("Ampliación Huachocolpa", 167, "Nuevo");
        Assert.IsFalse(p.EsGranProyecto());
    }

    [TestMethod]
    public void TotalProyectos_DebeContarCorrectamente()
    {
        var service = new CarteraService();
        service.AgregarProyecto(new ProyectoMinero("Proyecto A", 400, "Activo"));
        service.AgregarProyecto(new ProyectoMinero("Proyecto B", 300, "Activo"));

        Assert.AreEqual(2, service.TotalProyectos());
    }
}