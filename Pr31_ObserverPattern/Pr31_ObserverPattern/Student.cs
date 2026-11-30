using System;
using System.Collections.Generic;
using System.Text;

namespace Pr31_ObserverPattern
{
    public class Student : Person, IObserver
    {
        private ISubject _subject;
        public string Message { get; set; }
        
        public Student(ISubject subject, string name)
            : base(name)
        {
            _subject = subject;
            if (subject is Academy academySubject)
                Message = academySubject.Message;
        }

        public void Update()
        {
            if (_subject is Academy academySubject)
            {
                Message = academySubject.Message;
                Console.WriteLine($"Studerende {Name} modtog nyheden '{Message}' fra akademiet {academySubject.Name}");
            }
        }
    }
}
