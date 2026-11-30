// Основной синтаксис XPath
// Синтаксис	Назначение
// /	Переход к непосредственному дочернему элементу
// //	Поиск среди потомков любой глубины
// .	Текущий элемент
// ..	Родительский элемент
// @	Обращение к атрибуту
// *	Любой тег
// []	Условие фильтрации или индекс
// text()	Текстовые узлы элемента
// \|	Объединение результатов поиск

//  По id
// By.XPath("//input[@id='login']");
//  По name
// By.XPath("//input[@name='username']");
//  По class
// By.XPath("//input[@class='form-control']");
//  По placeholder
// By.XPath("//input[@placeholder='Введите логин']");

//  По id независимо от тега
// By.XPath("//*[@id='login']");
// Можно проверять само наличие атрибута, независимо от его значения:
// By.XPath("//input[@disabled]");
// By.XPath("//input[@placeholder]");

//Точное совпадение текста:
//By.XPath("//button[normalize-space(.)='Войти']");

// contains() — частичное совпадение
// <button id="submit-12345">Отправить заявку</button>
//  По части атрибута
// By.XPath("//button[contains(@id, 'submit')]");
//  По части текста
// By.XPath("//button[contains(., 'Отправить')]");
//  По части класса
// By.XPath("//button[contains(@class, 'primary')]");

// starts-with() — начинается с
// By.XPath("//button[starts-with(@id, 'submit-')]");
// normalize-space() — нормализация пробелов <button>   Войти    в систему   </button>
// By.XPath("//button[normalize-space(.)='Войти в систему']");
// not() — отрицание условия
//  Input без атрибута disabled
// By.XPath("//input[not(@disabled)]");
//  Кнопки без определенного текста
// By.XPath("//button[not(normalize-space(.)='Удалить')]");

// last() — последний элемент
// By.XPath("(//button)[last()]");
// position() — позиция элемента
// By.XPath("(//button)[position() <= 3]");
// Вернёт первые три кнопки при использовании FindElements().

// Комбинирование условий
// AND — все условия должны выполняться
// By.XPath("//input[@type='text' and @name='login']");
// Альтернативная запись:
// By.XPath("//input[@type='text'][@name='login']");
// OR — хотя бы одно условие
// By.XPath("//input[@type='text' or @type='email']");
// Комбинированные условия
// By.XPath("//button[contains(@class, 'primary') and text()='Войти']");
// Поиск нескольких тегов
// By.XPath("//input | //textarea");
// Поиск по нескольким классам
// By.XPath("//button[contains(@class, 'primary') and contains(@class, 'active')]");

// XPath	Область поиска
// //input	Весь документ
// .//input	Все потомки текущего элемента
// ./input	Непосредственные дочерние элементы
// ..	Родитель текущего элемента



using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace FirstTest
{
    public class UnitTest1
    {

        private readonly ICollection<string> requests = ["Курочка КФС", "5090", "Кукла за 4500", "Делька самая классная?", "Черный бумер", "Как жить в 30 лет"];


        [Fact]
        public async Task Test1Async()
        {
            using IWebDriver wd = new ChromeDriver();
            await wd.Navigate().GoToUrlAsync("E:\\repos\\selenium\\wwwroot\\selectors.html");

            var wait = new WebDriverWait(wd, TimeSpan.FromSeconds(10));

            foreach (var request in requests)
            {
                var searchInput = wait.Until(d => d.FindElement(By.Id("search")));

                searchInput.SendKeys(request);

                await Task.Delay(2000);

                var button = wait.Until(d => d.FindElement(By.Id("search-button")));

                button.Click();

                var result = wait.Until(d => d.FindElement(By.Id("search-result")));
                Assert.Equal($"Вы искали: {request}", result.Text);
            }
        }

        [Fact]
        public async Task Test2Async()
        {
            using IWebDriver wd = new ChromeDriver();
            await wd.Navigate().GoToUrlAsync("C:\\Users\\senior\\Desktop\\QA\\index.html");

            var wait = new WebDriverWait(wd, TimeSpan.FromSeconds(10));

           var username = wait.Until(d => d.FindElement(By.XPath("//input[@id='username' and @placeholder='Ваше имя']")));
           username.Click();
           username.SendKeys("Дмитрий");

           var cities = wait.Until(d => d.FindElement(By.XPath("//select[@id='city']")));
           cities.Click();

            var city = wait.Until(d => d.FindElement(By.XPath("//option[@value='kazan']")));
            city.Click();

            var back = wait.Until(d => d.FindElement(By.XPath("//h2")));
            back.Click();

            var isAgree = wait.Until(d => d.FindElement(By.XPath("//input[@id='agree']")));
            isAgree.Click();

            var submit = wait.Until(d => d.FindElement(By.XPath("//button[@id='submit-button']")));
            submit.Click();

            System.Console.WriteLine();
        }

    [Fact]
        public async Task Test3Async()
        {
            using IWebDriver wd = new ChromeDriver();
            await wd.Navigate().GoToUrlAsync("C:\\Users\\senior\\Desktop\\QA\\index.html");

            var wait = new WebDriverWait(wd, TimeSpan.FromSeconds(10));

            var link1 = wait.Until(d => d.FindElement(By.LinkText("Документация Selenium")));
            var link2 = wait.Until(d => d.FindElement(By.XPath("//a[normalize-space(.)='Документация Selenium']")));
            if(link1.Text != link2.Text) Assert.Fail();

            System.Console.WriteLine();
        }

        [Fact]
        public async Task Test4Async()
        {
            using IWebDriver wd = new ChromeDriver();
            await wd.Navigate().GoToUrlAsync("C:\\Users\\senior\\Desktop\\QA\\index.html");

            var wait = new WebDriverWait(wd, TimeSpan.FromSeconds(10));

          var elements = wait.Until(d => d.FindElements(By.XPath("//*[@placeholder]")));

          var tagNames = elements.Select(e => e.TagName).ToList();

            System.Console.WriteLine();
        }
    }
}
