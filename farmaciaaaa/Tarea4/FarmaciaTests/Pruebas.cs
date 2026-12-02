using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace FarmaciaTests;

[TestFixture, Category("HU1-Login")]
public class HU1_Login : BaseTest
{
    [Test] public void HU1_Feliz_LoginCorrecto()
    {
        Login();
        Assert.That(Esperar(By.Id("btnGuardar")).Displayed);
        StringAssert.DoesNotContain("login.html", D.Url);
    }

    [Test] public void HU1_Negativa_ClaveIncorrecta()
    {
        Login("admin", "mala");
        EsperarTexto(By.Id("msg"), "incorrectos");
        StringAssert.Contains("login.html", D.Url);
    }

    [Test] public void HU1_Limites_UsuarioDe255Caracteres()
    {
        Login(new string('a', 300), "x");
        EsperarTexto(By.Id("msg"), "incorrectos");
    }
}

[TestFixture, Category("HU2-Crear")]
public class HU2_Crear : BaseTest
{
    [Test] public void HU2_Feliz_CrearMedicamento()
    {
        LoginOk(); var n = Unico(); Crear(n);
        EsperarTexto(By.Id("msg"), "Guardado");
        Assert.That(Esperar(Fila(n)).Displayed);
    }

    [Test] public void HU2_Negativa_NombreVacio()
    {
        LoginOk(); Crear("");
        EsperarTexto(By.Id("msg"), "obligatorio");
    }

    [Test] public void HU2_Limites_Nombre50Si_51No()
    {
        LoginOk();
        Crear(new string('N', 50));
        EsperarTexto(By.Id("msg"), "Guardado");
        Crear(new string('N', 51));
        EsperarTexto(By.Id("msg"), "50 caracteres");
    }
}

[TestFixture, Category("HU3-Leer")]
public class HU3_Leer : BaseTest
{
    [Test] public void HU3_Feliz_MedicamentoCreadoApareceEnLista()
    {
        LoginOk(); var n = Unico(); Crear(n, "99.99", "7");
        var fila = Esperar(Fila(n));
        StringAssert.Contains("99.99", fila.Text);
        StringAssert.Contains("7", fila.Text);
    }

    [Test] public void HU3_Negativa_SinSesionRedirigeALogin()
    {
        D.Navigate().GoToUrl(Url + "/");
        new WebDriverWait(D, TimeSpan.FromSeconds(5)).Until(d => d.Url.Contains("login.html"));
        Assert.Pass();
    }

    [Test] public void HU3_Limites_DiezMedicamentosEnLista()
    {
        LoginOk();
        for (int i = 0; i < 10; i++)
        {
            Crear(Unico()); EsperarTexto(By.Id("msg"), "Guardado");
            D.Navigate().Refresh(); Esperar(By.Id("btnGuardar"));
        }
        Assert.That(D.FindElements(By.CssSelector("#tbody tr")).Count, Is.GreaterThanOrEqualTo(10));
    }
}

[TestFixture, Category("HU4-Actualizar")]
public class HU4_Actualizar : BaseTest
{
    [Test] public void HU4_Feliz_EditarNombre()
    {
        LoginOk(); var n = Unico(); Crear(n); Esperar(Fila(n));
        D.FindElement(By.XPath($"//tr[td[text()='{n}']]//button[@class='btn-editar']")).Click();
        var nuevo = n + "X";
        Llenar(nuevo, "20", "3"); Guardar();
        Assert.That(Esperar(Fila(nuevo)).Displayed);
    }

    [Test] public void HU4_Negativa_PrecioNegativo()
    {
        LoginOk(); var n = Unico(); Crear(n); Esperar(Fila(n));
        D.FindElement(By.XPath($"//tr[td[text()='{n}']]//button[@class='btn-editar']")).Click();
        Llenar(n, "-5", "3"); Guardar();
        EsperarTexto(By.Id("msg"), "precio");
    }

    [Test] public void HU4_Limites_Precio001Si_0No()
    {
        LoginOk(); var n = Unico(); Crear(n); Esperar(Fila(n));
        D.FindElement(By.XPath($"//tr[td[text()='{n}']]//button[@class='btn-editar']")).Click();
        Llenar(n, "0", "3"); Guardar();
        EsperarTexto(By.Id("msg"), "precio");
        Llenar(n, "0.01", "3"); Guardar();
        EsperarTexto(By.Id("msg"), "Guardado");
    }
}

[TestFixture, Category("HU5-Eliminar")]
public class HU5_Eliminar : BaseTest
{
    By BtnEliminar(string n) => By.XPath($"//tr[td[text()='{n}']]//button[@class='btn-eliminar']");

    [Test] public void HU5_Feliz_EliminarMedicamento()
    {
        LoginOk(); var n = Unico(); Crear(n); Esperar(Fila(n));
        D.FindElement(BtnEliminar(n)).Click();
        D.SwitchTo().Alert().Accept();
        EsperarTexto(By.Id("msg"), "Eliminado");
        Assert.That(D.FindElements(Fila(n)), Is.Empty);
    }

    [Test] public void HU5_Negativa_CancelarConfirmacionNoElimina()
    {
        LoginOk(); var n = Unico(); Crear(n); Esperar(Fila(n));
        D.FindElement(BtnEliminar(n)).Click();
        D.SwitchTo().Alert().Dismiss();
        Assert.That(D.FindElements(Fila(n)), Is.Not.Empty);
    }

    [Test] public void HU5_Limites_EliminarMedicamentoConCantidad0()
    {
        LoginOk(); var n = Unico(); Crear(n, "0.01", "0"); Esperar(Fila(n));
        D.FindElement(BtnEliminar(n)).Click();
        D.SwitchTo().Alert().Accept();
        EsperarTexto(By.Id("msg"), "Eliminado");
        Assert.That(D.FindElements(Fila(n)), Is.Empty);
    }
}
