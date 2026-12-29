namespace Lesson7
{
	internal class Program
	{

		//private string x = "sdsd";
		static void Main(string[] args)
		{
			#region method

			//Program.Test();
			//Console.WriteLine();

			//int x = 5;
			//string text = "Hello";

			//Console.WriteLine(text.ToUpper());



			//Random rand = new();
			//rand.Next();





			//List<int> numbers = new();

			//oop


			#endregion




			//Test x = new();
			//x.TestSomething2();

			//Test.TestSomething();


			//int x = 5;


			Product product = new();
			Product product2 = new("Phone");
			Product product3 = new("Phone", "Electornics");
			Product product4 = new("Phone", "Electornics", 100);
			//{ }  



			product.Title = Console.ReadLine();
			product.Price = 100;
			product.Category = "Electronics";


			//decimal afterSale = product.Sale(20);   // 80

			//Console.WriteLine(product.Sale(20));

			int x = 20;
			Product.Print(x);


			string text = "tetx";
			Console.WriteLine(text.Length);

			

			Console.WriteLine(product.Category);



		}


		//static void Test()
		//{
		//	// oop 

		//}
	}




	internal class Test
	{

		static int x = 5;
		string text = "Test";

		public static void TestSomething()
		{
			Console.WriteLine("Hello");
			Console.WriteLine(x);
		}

		public void TestSomething2()
		{
			Console.WriteLine(text);
		}
	}

}
