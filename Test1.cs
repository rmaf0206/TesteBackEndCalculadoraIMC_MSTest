using Calculadora_IMC_WEB.Services;

namespace ExecucaoTesteIMC_MSTeste;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void AbaixoPeso()
    {
        var servico = new ImcCalculatorService();
        double peso = 50.0;
        double altura = 1.70;

        var resultado = servico.CalcularImc(peso, altura);

        Assert.AreEqual(17.30, resultado.Imc);
    }

    [TestMethod]
    public void PesoNormal()
    {
        var servico = new ImcCalculatorService();
        double peso = 70.0;
        double altura = 1.75;

        var resultado = servico.CalcularImc(peso, altura);

        Assert.AreEqual(22.86, resultado.Imc);
    }

    [TestMethod]
    public void Sobrepeso()
    {
        var servico = new ImcCalculatorService();
        double peso = 85.0;
        double altura = 1.75;

        var resultado = servico.CalcularImc(peso, altura);

        Assert.AreEqual(27.76, resultado.Imc);
    }

    [TestMethod]
    public void ObesidadeGrau1()
    {
        var servico = new ImcCalculatorService();
        double peso = 95.0;
        double altura = 1.75;

        var resultado = servico.CalcularImc(peso, altura);

        Assert.AreEqual(31.02, resultado.Imc);
    }

    [TestMethod]
    public void PesoNegativo()
    {
        var servico = new ImcCalculatorService();
        double peso = -70.0;
        double altura = 1.75;

        var resultado = servico.CalcularImc(peso, altura);

        Assert.AreEqual(-22.86, resultado.Imc);

        if (resultado.Imc == -22.86)
        {
            Console.WriteLine ("Não é possivel fazer um cálculo de IMC com valores negativos");
        }
        else
        {
            Console.WriteLine ("Não é possivel fazer um cálculo de IMC com valores negativos");
        }
    }
}
