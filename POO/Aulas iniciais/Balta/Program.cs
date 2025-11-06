using Balta.ContentContext;
using Balta.NotificationContext;
using Balta.SubscriptionContext;

namespace Balta;

class Program
{
    static void Main(string[] args)
    {
        var articles = new List<Article>();
        articles.Add(new Article("Artigo sobre OOP", "orientacao-objetos"));
        articles.Add(new Article("Artigo sobre C#", "csharp"));
        articles.Add(new Article("Artigo sobre .NET", ".net"));

        foreach (var article in articles)
        {
            /*Console.WriteLine(article.Id);
            Console.WriteLine(article.Title);
            Console.WriteLine(article.Url);*/
        }

        var courses = new List<Course>();
        var courseOop = new Course("Fundamentos OOP", "fundamentos-oop");
        var courseCsharp = new Course("Fundamentos C#", "fundamentos-csharp");
        var courseAsp = new Course("Fundamentos .NET", "fundamentos-aspnet");

        courses.Add(courseOop);
        courses.Add(courseCsharp);
        courses.Add(courseAsp);


        var careers = new List<Career>();
        var careerDotnet = new Career("Especialista .net", "especialista-dotnet");
        var careerItem2 = new CareerItem(2, "Aprenda OOP", "", null);
        var careerItem = new CareerItem(1, "Comece por aqui", "", courseAsp);
        var careerItem3 = new CareerItem(3, "Aprenda .NET", "", courseCsharp);
        careerDotnet.Items.Add(careerItem2);
        careerDotnet.Items.Add(careerItem);
        careerDotnet.Items.Add(careerItem3);
        careers.Add(careerDotnet);


        foreach (var career in careers)
        {
            Console.WriteLine(career.Title);
            foreach (var item in career.Items.OrderBy(x => x.Order))
            {
                Console.WriteLine($"{item.Order} - {item.Title}");
                Console.WriteLine(item.Course?.Title);
                Console.WriteLine(item.Course?.Level);

                foreach (var notification in item.Notifications)
                {
                    Console.WriteLine($"{notification.Property} - {notification.Message}");
                }
            }
        }

        var payPalSubscription = new PayPalSubscription();
        var student = new Student();
        student.CreateSubscription(payPalSubscription);
        

        
        

    }
}
