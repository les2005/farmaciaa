using AventStack.ExtentReports;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace FarmaciaTests;

public abstract class BaseTest
{
    protected IWebDriver D = null!;
    protected const string Url = "http://localhost:5000";
    ExtentTest _test = null!;

    [SetUp]
    public void Setup()
    {
        D = new ChromeDriver();
        D.Manage().Window.Maximize();
        _test = Global.Extent.CreateTest(TestContext.CurrentContext.Test.Name);
    }

    [TearDown]
    public void Teardown()
    {
        var nombre = TestContext.CurrentContext.Test.Name.Replace("\"", "");
        var ruta = Path.GetFullPath($"Reportes/Capturas/{nombre}_{DateTime.Now:HHmmss}.png");
        ((ITakesScreenshot)D).GetScreenshot().SaveAsFile(ruta);
        var ok = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Passed;
        if (ok) _test.Pass("Prueba exitosa"); else _test.Fail(TestContext.CurrentContext.Result.Message);
        _test.AddScreenCaptureFromPath(ruta);
        D.Quit();
    }

    // ---------- Helpers ----------
    protected IWebElement Esperar(By by) =>
        new WebDriverWait(D, TimeSpan.FromSeconds(5)).Until(d => d.FindElement(by));

    protected void EsperarTexto(By by, string contiene) =>
        new WebDriverWait(D, TimeSpan.FromSeconds(5)).Until(d => d.FindElement(by).Text.Contains(contiene));

    protected void Login(string user = "admin", string clave = "Admin123*")
    {
        D.Navigate().GoToUrl(Url + "/login.html");
        Esperar(By.Id("usuario")).SendKeys(user);
        D.FindElement(By.Id("clave")).SendKeys(clave);
        D.FindElement(By.Id("btnLogin")).Click();
    }

    protected void LoginOk()
    {
        Login();
        Esperar(By.Id("btnGuardar"));
    }

    protected void Llenar(string nombre, string precio, string cantidad)
    {
        foreach (var (id, v) in new[] { ("nombre", nombre), ("precio", precio), ("cantidad", cantidad) })
        {
            var e = D.FindElement(By.Id(id));
            e.Clear();
            e.SendKeys(v);
        }
    }

    protected void Guardar() => D.FindElement(By.Id("btnGuardar")).Click();

    protected void Crear(string nombre, string precio = "10.5", string cantidad = "5")
    {
        Llenar(nombre, precio, cantidad);
        Guardar();
    }

    protected By Fila(string nombre) => By.XPath($"//tr[td[text()='{nombre}']]");
    protected string Unico(string p = "Med") => p + Guid.NewGuid().ToString("N")[..6];
    protected string Msg => D.FindElement(By.Id("msg")).Text;
}
