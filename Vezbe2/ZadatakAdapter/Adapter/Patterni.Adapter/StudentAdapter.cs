using System;
using System.Collections.Generic;
using System.Text;

namespace Patterni.Adapter
{
	public class StudentAdapter : Zaposleni
	{
		private Student student;

		public StudentAdapter(Student student)
        {
			this.student = student;
        }

        public override void Ispisi()
        {
            Console.WriteLine($"{student.firstName} {student.lastName}\n");
        }
    }
}
