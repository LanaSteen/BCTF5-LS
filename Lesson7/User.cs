using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson7
{
	internal class User
	{
		public static  string Description = "User";
		public string FirstName; // field
		public string LastName { get; set; } // property


		//prop 
		public int MyProperty { get; set; }  // property

		//propfull
		private int age;   ///  stored 20

		public int Age  // pipe
		{
			get { return age; }
			set 
			{
			  if(value <0 || value > 120)
				{
					age = 0;
				}
				else
				{
					age = value;
				}
			
			}
		}

	}
}
