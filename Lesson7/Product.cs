using System;
using System.Collections.Generic;
using System.Text;

//.net 11 - c#15
//.net 10 - c#14
//.net 8 - c# 12

namespace Lesson7
{
	internal class Product
	{

		//overload

		public Product() { }

		public Product(string title)
		{
			Title = title;
		}
		public Product(string title, decimal price)
		{
			Title = title;
			Price = price;
		}
		public Product(string title, string category)
		{
			Title = title;
			Category = category;
		}
		public Product(string title, string category, decimal price)
		{
			Title = title;
			Category = category;
			Price = price;
		}

		public string Title { get; set; }
		public decimal Price { get; set; }
		public string Category { get; set; }



		                       
		public decimal Sale(decimal	sale)
		{
			PrintDescription();
			return Price - Price * sale / 100;
			
		}

		public static void Print(decimal sale)
		{
			Console.WriteLine($"There is {sale} percent sale");
		}


		public  void PrintDescription()
		{
			Console.WriteLine($"{Title} {Price} {Category}");
		}
	}
}
