using System;
using System.Collections.Generic;
using System.Text;

namespace Patterni.Adapter
{
	public class Person
	{
		public string firstName;
		public string lastName;

		public Person(string firstName, string lastName)
        {
			this.firstName = firstName;
			this.lastName = lastName;
        }
	}
}
