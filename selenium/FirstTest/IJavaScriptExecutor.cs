using System.Text.Json;
using OpenQA.Selenium;

namespace FirstTest;

public class JavaScriptExecutor
{
    private readonly IWebDriver _webDriver;
    private readonly IJavaScriptExecutor _javaScriptDriver;

    public JavaScriptExecutor(IWebDriver webDriver)
    {
        _webDriver = webDriver;
        _javaScriptDriver = (IJavaScriptExecutor)webDriver;
    }

    [Fact]
    public async Task ExecuteScript1()
    {
        // ExecuteScript()	Синхронное выполнение JavaScript
        // ExecuteAsyncScript()	Выполнение JavaScript с ожиданием вызова callback

        //Выполнение произвольного JavaScript:
        _javaScriptDriver.ExecuteScript("alert('Hello World');");

        // Получение результата:
        var title = (string)_javaScriptDriver.ExecuteScript("return document.title;")!;

        // Передача аргументов из C# в JavaScript:
        _javaScriptDriver.ExecuteScript("console.log(arguments[0], arguments[1]);", "Hello", 123);

        // Можно передавать и IWebElement:
        var element = _webDriver.FindElement(By.Id("button"));
        _javaScriptDriver.ExecuteScript("arguments[0].click();", element);

        // выполнение JavaScript, результат которого будет получен позднее.
        _webDriver.Manage().Timeouts().AsynchronousJavaScript = TimeSpan.FromSeconds(10);

        var result = _javaScriptDriver.ExecuteAsyncScript("""
            const callback = arguments[arguments.length - 1];

            setTimeout(() => {
                callback("Completed");
            }, 2000);
            """);
        // Selenium будет ожидать вызова callback. 
        // Если он не будет вызван за установленное время, возникнет исключение тайм-аута.
        // Важно: ExecuteAsyncScript() не делает вызов неблокирующим для C#.
        // Метод ожидает завершения JavaScript.
    }

    [Fact]
    public async Task ScrollTo()
    {
        //Прокрутка до элемента
         var element = _webDriver.FindElement(By.Id("button"));
        _javaScriptDriver.ExecuteScript("arguments[0].click();", element);

        _javaScriptDriver.ExecuteScript(
            "arguments[0].scrollIntoView({block: 'center'});",
            element);

        // В начало страницы
        _javaScriptDriver.ExecuteScript("window.scrollTo(0, 0);");

        // В конец страницы
        _javaScriptDriver.ExecuteScript(
            "window.scrollTo(0, document.body.scrollHeight);"
        );

        // На 500 пикселей вниз
        _javaScriptDriver.ExecuteScript("window.scrollBy(0, 500);");
    }

    [Fact]
    public async Task GetWebElement()
    {

        //Получение элемента
        var element = (IWebElement)_javaScriptDriver.ExecuteScript("""
            return document.querySelector('#button');
            """)!;

        //Получение текста элемента
        var text = (string)_javaScriptDriver.ExecuteScript("""
            return document.querySelector('#title').innerText;
            """)!;

        //Получение значения Input
        var value = (string)_javaScriptDriver.ExecuteScript("""
            return document.querySelector('#login').value;
            """)!;

        //Получение атрибутов
        var value1 = (string)_javaScriptDriver.ExecuteScript("""
            return document.querySelector('#login')
                .getAttribute('placeholder');
            """)!;

        //Проверка наличия атрибута
        var exists = (bool)_javaScriptDriver.ExecuteScript("""
            return document.querySelector('#login')
                .hasAttribute('readonly');
            """)!;

        //Получение DOM-свойств
        var isChecked = (bool)_javaScriptDriver.ExecuteScript("""
            return document.querySelector('#checkbox').checked;
            """)!;

        //Получение состояния загрузки страницы
        var state = _javaScriptDriver.ExecuteScript("return document.readyState;");

        //Получение нескольких свойств одновременно
        var result = _javaScriptDriver.ExecuteScript("""
            const element = document.querySelector('#login');

            return {
                value: element.value,
                disabled: element.disabled,
                readOnly: element.readOnly,
                placeholder: element.placeholder
            };
            """);

        var data = (Dictionary<string, object>)result!;

        var value3 = (string)data["value"];
        var disabled = (bool)data["disabled"];
    }

    [Fact]
    public async Task LocalAndSessionStorage()
    {
        // Запись
        _javaScriptDriver.ExecuteScript(
            "localStorage.setItem(arguments[0], arguments[1]);",
            "key", "value");

        // Чтение
        var value = _javaScriptDriver.ExecuteScript(
            "return localStorage.getItem(arguments[0]);",
            "key");

        // Удаление
        _javaScriptDriver.ExecuteScript(
            "localStorage.removeItem(arguments[0]);",
            "theme");

        // Очистка
        _javaScriptDriver.ExecuteScript("localStorage.clear();");

        // Запись
        _javaScriptDriver.ExecuteScript("sessionStorage.setItem('key', 'value');");

        // Чтение
        var value2 = _javaScriptDriver.ExecuteScript(
            "return sessionStorage.getItem('key');");

        // Удаление
        _javaScriptDriver.ExecuteScript("sessionStorage.removeItem('key');");

        // Очистка
        _javaScriptDriver.ExecuteScript("sessionStorage.clear();");
    }

    [Fact]
    public async Task StateApp()
    {
        //Проверка загрузки страницы
        var state = (string)_javaScriptDriver.ExecuteScript("return document.readyState;")!;

        //Проверка глобальных переменных приложения
        var isReady = (bool)_javaScriptDriver.ExecuteScript("""
            return window.appReady === true;
            """)!;
    }

    [Fact]
    public async Task ShadowDom()
    {
        // Режимы Shadow DOM
        // Режим	Описание
        // open	Доступен через JavaScript-свойство shadowRoot
        // closed	Свойство shadowRoot возвращает null
        var input = (IWebElement)_javaScriptDriver.ExecuteScript("""
            return document
                .querySelector('custom-component')
                .shadowRoot
                .querySelector('#login');
            """)!;

        input.SendKeys("admin");
    }

    [Fact]
    public async Task TroubleShooting()
    {
        //Проверка существования элемента в DOM
        var exists = (bool)_javaScriptDriver.ExecuteScript("""
            return document.querySelector('#button') !== null;
            """)!;
        
        //Получение HTML элемента
        var element = (IWebElement)_javaScriptDriver.ExecuteScript("""
            return document.querySelector('#button');
            """)!;
        var html = (string)_javaScriptDriver.ExecuteScript(
            "return arguments[0].outerHTML;", element)!;

        //Проверка видимости элемента
        var result = _javaScriptDriver.ExecuteScript("""
            const element = arguments[0];
            const style = getComputedStyle(element);

            return {
                display: style.display,
                visibility: style.visibility,
                opacity: style.opacity,
                hidden: element.hidden,
                width: element.offsetWidth,
                height: element.offsetHeight
            };
            """, element);
        
        //MutationObserver — отслеживание изменений DOM
        _javaScriptDriver.ExecuteScript("""
            window.domObserver?.disconnect();
            window.domChanges = [];

            window.domObserver = new MutationObserver(mutations => {
                for (const mutation of mutations) {
                    window.domChanges.push({
                        type: mutation.type,
                        target: mutation.target.nodeName,
                        attribute: mutation.attributeName,
                        added: mutation.addedNodes.length,
                        removed: mutation.removedNodes.length,
                        time: Date.now()
                    });
                }
            });

            window.domObserver.observe(document.body, {
                childList: true,
                attributes: true,
                characterData: true,
                subtree: true
            });
            """);
        
        //Получение изменений
        var json = (string)_javaScriptDriver.ExecuteScript("""
            return JSON.stringify(window.domChanges);
            """)!;

        var changes = JsonSerializer.Deserialize<JsonElement>(json);

        //Удаление наблюдателя
        _javaScriptDriver.ExecuteScript("""
            window.domObserver?.disconnect();

            delete window.domObserver;
            delete window.domChanges;
            """);
    }

}