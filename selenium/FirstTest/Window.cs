using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace FirstTest;

//Основные свойства и методы
// WindowHandles	Идентификаторы всех окон и вкладок
// CurrentWindowHandle	Идентификатор текущего окна
// SwitchTo().Window(handle)	Переключение на другое окно
// SwitchTo().NewWindow(type)	Создание нового окна или вкладки
// Close()	Закрытие текущего окна
// Quit()	Завершение всей сессии браузера
// SwitchTo().Frame() — переключение в iframe.
// SwitchTo().ParentFrame() — родительский iframe.
// SwitchTo().DefaultContent() — основной документ.
// SwitchTo().Alert() — JavaScript Alert.
// Accept() — подтверждение Alert.
// Dismiss() — отмена Alert.
// SendKeys() — ввод в JavaScript Prompt.

public class Window
{
    private readonly IWebDriver _webDriver;

    public Window(IWebDriver webDriver)
    {
        _webDriver = webDriver;
    }

    [Fact]
    public async Task WindowHandles()
    {
        //Получение открытых окон
        var handles = _webDriver.WindowHandles;

        foreach (var handle in handles)
        {
            Console.WriteLine(handle);
            _webDriver.SwitchTo().Window(handle);
        }

        string currentHandle = _webDriver.CurrentWindowHandle;

        //Новая вкладка
        _webDriver.SwitchTo().NewWindow(WindowType.Tab);
        //Новое окно
        _webDriver.SwitchTo().NewWindow(WindowType.Window);
    }

    [Fact]
    public async Task FindWindow()
    {
        foreach (var handle in _webDriver.WindowHandles)
        {
        _webDriver.SwitchTo().Window(handle);

        if (_webDriver.Title.Contains("Документация"))
            break;
        }
    }

    [Fact]
    public async Task FrameWindow()
    {
       //Переключает контекст Selenium на указанный фрейм.
       //Существует три перегрузки:
       //По индексу:
        _webDriver.SwitchTo().Frame(0);
        //По атрибуту id или name:
        _webDriver.SwitchTo().Frame("payment-frame");
        //По IWebElement:
        var frame = _webDriver.FindElement(By.CssSelector("iframe"));
        _webDriver.SwitchTo().Frame(frame);

        //Переключает контекст на один уровень вверх — в родительский документ.
        //Особенно полезно при работе с вложенными iframe.
        _webDriver.SwitchTo().ParentFrame();

        //Возвращает контекст в основной документ независимо от глубины вложенности фреймов.
        _webDriver.SwitchTo().DefaultContent();
    }

   [Fact]
    public async Task AlertWindow()
    {
        //Получает доступ к открытому JavaScript-диалогу.
        IAlert alert = _webDriver.SwitchTo().Alert();
        //Получение текста сообщения:
        var text = alert.Text;

        //Подтверждает диалог — аналог нажатия кнопки OK.
        _webDriver.SwitchTo().Alert().Accept();
        // Dismiss()
        //Отменяет действие — аналог нажатия кнопки Cancel.
        //Для обычного alert() без кнопки отмены работает аналогично Accept().
        _webDriver.SwitchTo().Alert().Dismiss();
        //Вводит текст в JavaScript Prompt.
        //Поддерживается только диалогами с полем ввода (prompt()).
        var alert2 = _webDriver.SwitchTo().Alert();
        alert.SendKeys("Hello World");
        alert.Accept();

        //Ожидание появления Alert
        var wait = new WebDriverWait(_webDriver, TimeSpan.FromSeconds(10));
        wait.IgnoreExceptionTypes(typeof(NoAlertPresentException));

        var alert3 = wait.Until(d => d.SwitchTo().Alert());
        alert3.Accept();
    }
}