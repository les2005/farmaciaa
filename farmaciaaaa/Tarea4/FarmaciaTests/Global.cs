using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;

namespace FarmaciaTests;

[SetUpFixture]
public class Global
{
    public static ExtentReports Extent = null!;

    [OneTimeSetUp]
    public void Init()
    {
        Directory.CreateDirectory("Reportes/Capturas");
        Extent = new ExtentReports();
        Extent.AttachReporter(new ExtentSparkReporter("Reportes/reporte.html"));
    }

    [OneTimeTearDown]
    public void Fin() => Extent.Flush();
}
