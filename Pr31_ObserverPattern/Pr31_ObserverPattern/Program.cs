namespace Pr31_ObserverPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ISubject p = new Academy("UCL", "Seebladsgade");

            IObserver s1 = new Student(p, "Jens");
            IObserver s2 = new Student(p, "Niels");
            IObserver s3 = new Student(p, "Susan");

            //p.Attach(s1);
            //p.Attach(s2);
            //p.Attach(s3);

            if (p is Academy pp)
            {
                pp.Students += s1.Update;
                pp.Students += s2.Update;
                pp.Students += s3.Update;

                pp.Message = "Så er der julefrokost!";

                pp.Students -= s2.Update;

                pp.Message = "Så er der fredagsbar!";
            }
            
        }

    }
}
