using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace FirstTest;
public class UnitTest3
{
    [Fact]
    public async Task NearElements()
    {
    using IWebDriver driver = new ChromeDriver();

    // Above — выше элемента
    // Найти поле Email относительно поля пароля.
    var email = driver.FindElement(RelativeBy.WithLocator(By.TagName("input"))
            .Above(By.Id("password")));

    // Below — ниже элемента
    // Найти поле пароля относительно поля Email.
    var password = driver.FindElement(RelativeBy.WithLocator(By.TagName("input"))
            .Below(By.Id("email")));

    // LeftOf — слева от элемента
    // Найти кнопку «Войти» относительно кнопки «Отмена».
    var login = driver.FindElement(RelativeBy.WithLocator(By.TagName("button"))
            .LeftOf(By.Id("cancel")));

    // RightOf — справа от элемента
    var cancel = driver.FindElement(RelativeBy.WithLocator(By.TagName("button"))
            .RightOf(By.Id("login")));

    // Near — рядом с элементом
    var label1 = driver.FindElement(RelativeBy.WithLocator(By.TagName("label"))
            .Near(By.Id("email")));


    // По умолчанию используется расстояние 50 пикселей. Можно указать собственное расстояние:
    var label2 = driver.FindElement(
        RelativeBy.WithLocator(By.TagName("label"))
            .Near(By.Id("email"), 100));

    //Комбинирование условий
    var username = driver.FindElement(
        RelativeBy.WithLocator(By.TagName("input"))
            .Below(By.Id("email"))
            .Above(By.Id("password")));






    }
}
