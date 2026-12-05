
// CSS-селектор	Что ищет
// input	По тегу
// #login	По ID
// .form-control	По классу
// .active	По классу
// .form-control.active	По наличию обоих классов
// input.form-control	По тегу и классу
// input#login	По тегу и ID
// *	Все элементы

// CSS-селектор	Условие поиска
// [placeholder]	Наличие атрибута
// [type='text']	Точное совпадение
// [name='username']	Точное совпадение
// [name^='user']	Начинается с user
// [name$='name']	Заканчивается на name
// [name*='ern']	Содержит ern
// [class~='active']	Содержит отдельное слово active
// [lang\|='en']	Равно en или начинается с en-

// CSS-селектор	Что ищет
// .container input	Потомка на любом уровне вложенности
// .container > div	Только непосредственных детей
// .form > input	Непосредственного ребёнка input
// input + button	Соседний button сразу после input
// input ~ button	Все последующие соседние button
// .form, .footer	Элементы одного или другого класса

// CSS-селектор	Что ищет
// input:checked	Отмеченные checkbox и radio
// input:disabled	Неактивные поля
// input:enabled	Активные поля
// input:required	Обязательные поля
// input:optional	Необязательные поля
// input:focus	Поля в фокусе
// input:valid	Валидные поля
// input:invalid	Невалидные поля
//Отрицание через :not() By.CssSelector("input:not(:disabled)");
// [attr]	Атрибут существует
// [attr1][attr2]	Логическое AND
// [attr1],[attr2]	Логическое OR
//Группировка условий через :is() By.CssSelector("input:is([type='text'], [type='email'])");

using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace FirstTest
{
    public class UnitTest2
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
                var searchInput = wait.Until(d => d.FindElement(By.CssSelector("input#search")));

                searchInput.SendKeys(request);

                await Task.Delay(2000);

                var button = wait.Until(d => d.FindElement(By.CssSelector("button#search-button")));

                button.Click();

                var result = wait.Until(d => d.FindElement(By.CssSelector("div#search-result.result[role='status']")));
                Assert.Equal($"Вы искали: {request}", result.Text);
            }
        }

        [Fact]
        public async Task Test2Async()
        {
            using IWebDriver wd = new ChromeDriver();
            await wd.Navigate().GoToUrlAsync("C:\\Users\\senior\\Desktop\\QA\\index.html");

            var wait = new WebDriverWait(wd, TimeSpan.FromSeconds(10));

           var username = wait.Until(d => d.FindElement(By.CssSelector("input:is([id='username'][placeholder='Ваше имя'])")));
           username.Click();
           username.SendKeys("Дмитрий");

           var cities = wait.Until(d => d.FindElement(By.CssSelector("select#city")));
           cities.Click();

            var city = wait.Until(d => d.FindElement(By.CssSelector("option[value='kazan']")));
            city.Click();

            var back = wait.Until(d => d.FindElement(By.CssSelector("h2")));
            back.Click();

            var isAgree = wait.Until(d => d.FindElement(By.CssSelector("input#agree")));
            isAgree.Click();

            var submit = wait.Until(d => d.FindElement(By.CssSelector("button#submit-button")));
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
            //CssSelector не ищет по тексту
            //var link2 = wait.Until(d => d.FindElement(By.CssSelector("//a[normalize-space(.)='Документация Selenium']")));
            var link2 = wait.Until(d => d.FindElement(By.CssSelector("a[href*='help']")));

            if(link1.Text != link2.Text) Assert.Fail();

            System.Console.WriteLine();
        }

        [Fact]
        public async Task Test4Async()
        {
            using IWebDriver wd = new ChromeDriver();
            await wd.Navigate().GoToUrlAsync("C:\\Users\\senior\\Desktop\\QA\\index.html");

            var wait = new WebDriverWait(wd, TimeSpan.FromSeconds(10));

          var elements = wait.Until(d => d.FindElements(By.CssSelector("*[placeholder]")));

          var tagNames = elements.Select(e => e.TagName).ToList();

            System.Console.WriteLine();
        }
    }
}
