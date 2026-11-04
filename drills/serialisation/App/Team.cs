using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App
{
    public class Team
    {
        private List<Person> _personList = new();

        public void Add(Person person)
        {
            _personList.Add(person);
        }

        public Person FindByName(string name)
        {
            return _personList.Find(person => person.Name == name);
        }

        public Person Find(Person person)
        {
            return _personList.Find(teamPerson => teamPerson.Equals(person));
        }
    }
}
