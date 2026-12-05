using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace FirstTest;

public class Waits
{
    private readonly IWebDriver _webDriver;

    public Waits(IWebDriver webDriver)
    {
        _webDriver = webDriver;
    }

    [Fact]
    public async Task ImplicitWait()
    {
        //глобальная настройка Selenium, определяющая максимальное время ожидания при поиске элементов.
        _webDriver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(30);
        //Отключение
        _webDriver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
    }

    [Fact]
    public async Task ExplicitWait()
    {
        //ожидание выполнения конкретного условия в течение заданного времени.
        var wait = new WebDriverWait(_webDriver, TimeSpan.FromSeconds(15));
        using var cts = new CancellationTokenSource();
        //Ожидание появления элемента:
        wait.Until(d => d.FindElement(By.Id("button")), cts.Token);
        //Ожидание видимости:
        wait.Until(d => d.FindElement(By.Id("button")).Displayed, cts.Token);
        //Ожидание доступности:
        wait.Until(d => d.FindElement(By.Id("button")).Enabled, cts.Token);
        //Ожидание исчезновения элемента:
        wait.Until(d => d.FindElements(By.Id("loader")).Count == 0, cts.Token);

        //Дополнительные настройки
        // PollingInterval	Интервал проверки условия (по умолчанию 500 мс)
        // Message	Сообщение при истечении времени
        // IgnoreExceptionTypes()	Игнорируемые исключения
        var wait2 = new WebDriverWait(_webDriver, TimeSpan.FromSeconds(10))
        {
            PollingInterval = TimeSpan.FromMilliseconds(200),
            Message = "Элемент не появился"
        };

        wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
    }

    [Fact]
    public async Task DefaultWait()
    {
      var wait = new DefaultWait<IWebDriver>(_webDriver)
      {
        Timeout = TimeSpan.FromSeconds(10),
        PollingInterval = TimeSpan.FromMilliseconds(200),
        Message = "Кнопка не найдена"
      };

    wait.IgnoreExceptionTypes(
        typeof(NoSuchElementException),
        typeof(StaleElementReferenceException));
    
    using var cts = new CancellationTokenSource();

    var element = wait.Until(d =>
        {
            var el = d.FindElement(By.Id("button"));
            return el.Displayed && el.Enabled ? el : null;
        }, cts.Token);
    }
}