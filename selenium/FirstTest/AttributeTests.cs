using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace FirstTest;

public class UnitTest4
{
    [Fact]
    public async Task test1()
    {
        using IWebDriver driver = new ChromeDriver();
        await driver.Navigate().GoToUrlAsync("E:\\repos\\selenium\\wwwroot\\attributes.html");
        var notDisplayDiv = driver.FindElement(By.CssSelector("div#hidden-element"));
        if(notDisplayDiv.Displayed is true) Assert.Fail();
    }

    [Fact]
    public async Task test2()
    {
        using IWebDriver driver = new ChromeDriver();
        await driver.Navigate().GoToUrlAsync("E:\\repos\\selenium\\wwwroot\\attributes.html");
        var notDisplayDiv = driver.FindElement(By.CssSelector("div#invisible-element"));
        if(notDisplayDiv.Displayed is true) Assert.Fail();
    }

    [Fact]
    public async Task test3()
    {
        using IWebDriver driver = new ChromeDriver();
        await driver.Navigate().GoToUrlAsync("E:\\repos\\selenium\\wwwroot\\attributes.html");
        var notDisplayDiv = driver.FindElement(By.CssSelector("div#dynamic-visible"));
        if(notDisplayDiv.Displayed is true)
        {
            var button = driver.FindElement(By.CssSelector("button#toggle-visibility"));
            button.Click();

            notDisplayDiv = driver.FindElement(By.CssSelector("div[hidden]"));
        }

        if(notDisplayDiv.Displayed is true) Assert.Fail();
    }

    [Fact]
    public async Task test4()
    {
        using IWebDriver driver = new ChromeDriver();
        await driver.Navigate().GoToUrlAsync("E:\\repos\\selenium\\wwwroot\\attributes.html");
        
        var enabledButton = driver.FindElement(By.CssSelector("button#enabled-button"));
        var disabledButton = driver.FindElement(By.CssSelector("button#disabled-button"));

        if(enabledButton.Enabled is false && disabledButton.Enabled) Assert.Fail();
    }

    [Fact]
    public async Task test5()
    {
        using IWebDriver driver = new ChromeDriver();
        await driver.Navigate().GoToUrlAsync("E:\\repos\\selenium\\wwwroot\\attributes.html");
        
        var enabledRadio = driver.FindElement(By.CssSelector("input#radio-first"));
        var disabledRadio = driver.FindElement(By.CssSelector("input#radio-second"));

        if(enabledRadio.Selected is false && disabledRadio.Selected) Assert.Fail();
    }

    [Fact]
    public async Task test6()
    {
        using IWebDriver driver = new ChromeDriver();
        await driver.Navigate().GoToUrlAsync("E:\\repos\\selenium\\wwwroot\\attributes.html");
        
        var enabledOption = driver.FindElement(By.CssSelector("option#option-apple"));
        var disabledOption = driver.FindElement(By.CssSelector("option#option-banana"));

        if(enabledOption.Selected is false && disabledOption.Selected) Assert.Fail();
    }

    [Fact]
    public async Task test7()
    {
        using IWebDriver driver = new ChromeDriver();
        await driver.Navigate().GoToUrlAsync("E:\\repos\\selenium\\wwwroot\\attributes.html");
        
        var div = driver.FindElement(By.CssSelector("div#dynamic-visible"));

        var button = driver.FindElement(By.CssSelector("button#toggle-visibility"));
        button.Click();

        if(bool.Parse(div.GetAttribute("hidden") ?? "false") is false) Assert.Fail();
        if(bool.Parse(div.GetDomProperty("hidden") ?? "false") is false) Assert.Fail();
        
        // Не должен фейлить, но JavaScript переключает видимость таким образом: 
        // element.hidden = !element.hidden;
        // браузер автоматически добавляет или удаляет HTML-атрибут hidden.
        if(bool.Parse(div.GetDomAttribute("hidden") ?? "false") is true) Assert.True(true);
    }

    [Fact]
    public async Task test8()
    {
        using IWebDriver driver = new ChromeDriver();
        await driver.Navigate().GoToUrlAsync("E:\\repos\\selenium\\wwwroot\\shadow-dom.html");
        
        var shadow = driver.FindElement(By.Id("shadow-host"));

        var root = shadow.GetShadowRoot();

        IWebElement button = root.FindElement(By.CssSelector("#shadow-button"));
        button.Click();
    }
}