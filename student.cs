using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class student

    {
        public int id;
        public string name;
        public EventHandler studentfire;
        private int absentday;
        public int Absentday
        {
            get
            {
                return absentday;
            }
            set {
                absentday = value;
                if (value > 5)
                {
                    studentfire?.Invoke(this,  EventArgs.Empty);
                }
                
            }
        }
    }
}
