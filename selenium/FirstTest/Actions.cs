using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace FirstTest;

//Работа с мышью
// Click()	Клик в текущей позиции курсора
// Click(element)	Клик по элементу
// DoubleClick(element)	Двойной клик
// ContextClick(element)	Клик правой кнопкой мыши
// ClickAndHold(element)	Нажатие и удержание кнопки мыши
// Release()	Отпускание кнопки мыши
// MoveToElement(element)	Наведение курсора на элемент
// MoveByOffset(x, y)	Смещение курсора относительно текущей позиции
// MoveToLocation(x, y)	Перемещение курсора по координатам viewport
// DragAndDrop(source, target)	Перетаскивание элемента
// DragAndDropToOffset(element, x, y)	Перетаскивание на заданное расстояние

//Работа с клавиатурой
// SendKeys(keys)	Ввод текста или нажатие клавиш
// SendKeys(element, keys)	Ввод текста в указанный элемент
// KeyDown(key)	Зажатие клавиши
// KeyUp(key)	Отпускание клавиши

//Прокрутка страницы
// ScrollToElement(element)	Прокрутка до элемента
// ScrollByAmount(x, y)	Прокрутка на заданное количество пикселей
// ScrollFromOrigin(origin, x, y)	Прокрутка относительно заданной области

//Управление цепочкой
// Pause(TimeSpan)	Пауза между действиями
// Build()	Построение цепочки действий
// Perform()	Построение и выполнение цепочки
// Reset()	Очистка накопленной цепочки

public class ActionEdu
{
    private readonly IWebDriver _webDriver;

    public ActionEdu(IWebDriver webDriver)
    {
        _webDriver = webDriver;
    }

    [Fact]
    public async Task Action()
    {
        var actions = new ActionEdu(_webDriver);

    }

        [Fact]
    public async Task Examples()
    {
        var wait = new WebDriverWait(_webDriver, TimeSpan.FromSeconds(15));
        using var cts = new CancellationTokenSource();
        var menu = wait.Until(d => d.FindElement(By.Id("button")), cts.Token);
        var element = wait.Until(d => d.FindElement(By.Id("button")), cts.Token);
        var element1 = wait.Until(d => d.FindElement(By.Id("button")), cts.Token);
        var element2 = wait.Until(d => d.FindElement(By.Id("button")), cts.Token);
        var element3 = wait.Until(d => d.FindElement(By.Id("button")), cts.Token);
        var source = wait.Until(d => d.FindElement(By.Id("button")), cts.Token);
        var target = wait.Until(d => d.FindElement(By.Id("button")), cts.Token);
        var input = wait.Until(d => d.FindElement(By.Id("button")), cts.Token);

        // Наведение курсора (Hover)
        new Actions(_webDriver)
            .MoveToElement(menu)
            .Perform();

        // Двойной клик
        new Actions(_webDriver)
            .DoubleClick(element)
            .Perform();

        // Контекстное меню(ПКМ)
        new Actions(_webDriver)
            .ContextClick(element)
            .Perform();

        // Drag and Drop
        new Actions(_webDriver)
            .DragAndDrop(source, target)
            .Perform();

        //Аналог через отдельные действия:
        new Actions(_webDriver)
            .ClickAndHold(source)
            .MoveToElement(target)
            .Release()
            .Perform();
        
        // Комбинации клавиш например, Ctrl + A:
        new Actions(_webDriver)
            .Click(input)
            .KeyDown(Keys.Control)
            .SendKeys("a")
            .KeyUp(Keys.Control)
            .Perform();

        // Выделение нескольких элементов с зажатым Ctrl:
        new Actions(_webDriver)
            .KeyDown(Keys.Control)
            .Click(element1)
            .Click(element2)
            .Click(element3)
            .KeyUp(Keys.Control)
            .Perform();

        // Прокрутка страницы до конкретного элемента:
        new Actions(_webDriver)
            .ScrollToElement(element)
            .Perform();
        
        // Построение цепочки действий
        // Все действия выполняются последовательно.
        new Actions(_webDriver)
            .MoveToElement(input)
            .Click()
            .KeyDown(Keys.Control)
            .SendKeys("a")
            .KeyUp(Keys.Control)
            .SendKeys("New text")
            .SendKeys(Keys.Enter)
            .Perform();
        
        //Можно отдельно построить цепочку, а затем выполнить её:
        IAction action = new Actions(_webDriver)
            .MoveToElement(element)
            .DoubleClick()
            .Pause(TimeSpan.FromMilliseconds(200))
            .Build();

        action.Perform();

        var actions = new Actions(_webDriver).Click(element);
        actions.Perform(); // Выполнит клик
        actions.Perform(); // Цепочка уже пуста

        var actionBuilded = new Actions(_webDriver)
        .Click(element)
        .Build();
        
        actionBuilded.Perform(); // Выполнит клик
        actionBuilded.Perform(); // Повторно выполнит клик
    }
}