namespace Lesson3
{
	internal class Program
	{
		static void Main(string[] args)
		{

			#region if

			//Console.WriteLine("Enter your age: ");
			////int age = int.Parse(Console.ReadLine());

			//        // true                                                  // 20
			//	 //false                                                  // 0
			//bool isValidNumber = byte.TryParse(Console.ReadLine(), out byte age);


			//if (isValidNumber && age < 18)
			//{
			//	Console.WriteLine("You can not vote");
			//}
			//else if(isValidNumber &&  age >= 18 )
			//{
			//	Console.WriteLine("You can vote");
			//}
			//else
			//{
			//	Console.WriteLine("Invalid Age");
			//}


			#endregion


			//Console.WriteLine("Enter your gender");
			//string gender = Console.ReadLine();  // Male

			//switch(gender)
			//{
			//	case "Female": Console.WriteLine("You are female");
			//		break;
			//	case "Male": Console.WriteLine("You are male");
			//		break;
			//	default: Console.WriteLine("Invalid input");
			//		break;
			//}

			//if(gender == "Female")
			//{
			//	Console.WriteLine("You are female");
			//}
			//else if(gender == "Male")
			//{
			//	Console.WriteLine("You are male");
			//}
			//else
			//{
			//	Console.WriteLine("Invalid input ");  // other
			//}


			#region cw

			//string? ageInput = Console.ReadLine();
			//byte age;



			//if (!(!byte.TryParse(ageInput, out age) || age > 120) && age < 12)

			//{

			//	Console.WriteLine("Category: Child | Ticket price: 5 GEL");
			//}

			//else if (!(!byte.TryParse(ageInput, out age) || age > 120) && age <= 22)

			//{
			//	Console.WriteLine("Category: Student | Ticket price: 8 GEL");
			//}

			//else if (!(!byte.TryParse(ageInput, out age) || age > 120))
			//{
			//	Console.WriteLine("Category: Other | Ticket price: 12 GEL");
			//}
			//else
			//{
			//	Console.WriteLine("invalid input");
			//}


			#endregion


			Console.OutputEncoding = System.Text.Encoding.UTF8;
			Console.InputEncoding = System.Text.Encoding.Unicode;   

			Console.WriteLine("ქართული");
			string text = Console.ReadLine();
			Console.WriteLine(text);
		
		
		
		}
	}
}
