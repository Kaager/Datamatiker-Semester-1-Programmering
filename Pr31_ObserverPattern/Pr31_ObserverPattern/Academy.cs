using System;
using System.Collections.Generic;
using System.Text;

namespace Pr31_ObserverPattern
{
    public class Academy : Organization
    {
        //private List<IObserver> _students = new();
        public NotifyHandler? MessageChanged;
        private string _message;
        public string Message
        {
            get { return _message; }
            set
            {
                _message = value;
                MessageChanged();
            }
        }

        public Academy(string name, string address) 
            : base(name)
        {
            Address = address;
        }

/*        public void Attach(IObserver o)
        {
            //_students.Add(o);
            Students += new NotifyHandler(o.Update);
        }

        public void Detach(IObserver o)
        {
            //_students.Remove(o);
            Students -= new NotifyHandler(o.Update);
        }

        public void Notify()
        {
            //foreach(IObserver o in _students)
            //{
            //    o.Update();
            //}
            if (Students is not null)
                Students();
        }*/
    }
}
