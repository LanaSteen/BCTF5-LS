namespace Lesson6
{

	internal class Program
	{
	

		static void Main(string[] args)
		{

			 
			#region list

			//int[] nums = [20, 30, 60];

			//Console.WriteLine(nums.Length);

			//Array.Sort(nums);

			//List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

			//for (int i = 0; i < numbers.Count; i++)
			//{
			//	Console.WriteLine(numbers[i]);		
			//}

			//foreach (var item in numbers)
			//{
			//	Console.WriteLine(item);
			//}

			//Console.WriteLine(numbers.Count);



			//List<int> numbers2 = new();

			//numbers2.Add(20);
			//numbers2.Add(30);
			//numbers2.AddRange(20,0,60);
			//numbers2.AddRange(numbers);
			//numbers2.AddRange(nums);



			//int x = 5;
			//int y = 10;
			//numbers2.Add(x+y);

			//foreach (var item in numbers2)
			//{
			//	Console.WriteLine(item);
			//}



			//List<int> nums = new List<int>();

			//Console.WriteLine(nums.Count);  // 0
			//Console.WriteLine(nums.Capacity);  // 0


			//nums.Add(10);
			//Console.WriteLine(nums.Count);  // 1
			//Console.WriteLine(nums.Capacity);  // 4

			//nums.Add(10);
			//nums.Add(10);
			//nums.Add(10);
			//Console.WriteLine(nums.Count);  // 4
			//Console.WriteLine(nums.Capacity);  // 4
			//nums.Add(10);
			//Console.WriteLine(nums.Count);  // 4
			//Console.WriteLine(nums.Capacity);  // 8


			//nums.TrimExcess();

			//Console.WriteLine(nums.Count);  // 4
			//Console.WriteLine(nums.Capacity);  // 8


			#endregion


			#region local function

			//local function

			//print();

			//void print()
			//{
			//	Console.WriteLine("Hello");
			//}


			///  o o p 
			#endregion

			//Console.WriteLine();

			//Print();
			//Print();
			//Print();


			//string name = "George";
			//string lastName = "Doe";
			//int age = 20;

			//SayHello(  lastName, name, age);

			//string text = SayHello(lastName, name, age);   ///// error


			//int x = Random.Shared.Next(1,100);

			//string input = Console.ReadLine();


			//int sum = Sum();





			//Console.WriteLine(sum);

			//Console.WriteLine(Sum(20,30));


			//Print(100);
			//Print("text");



			List<int> list;


			SumMany();

			//SumMany([20, 30, 60]);


			int x = 5;

			ChangeNumber(ref x); // 


			Console.WriteLine(x); // 7

		}


		static int ChangeNumber(ref int num)
		{
			return num+=2;
		}



		//static int SumMany(int[] nums)
		//{
		//	int sum = 0;

		//	foreach (var item in nums)
		//	{
		//		sum += item;
		//	}

		//	return sum;
		//}


		static int SumMany(params int[] nums)
		{
			if (nums.Length == 0)
			{
				Console.WriteLine("There is not numbers in collection");
				///return default; // 0
			}

			int sum = 0;

			foreach (var item in nums)
			{
				sum += item;
			}

			return sum;
		}




		//recursion





		//static int Sum(int y)
		//{

		//	return 0;
		//}
		//static int Sum(int x = 0, int y = 0, int z = 0)
		//{

		//	return x + y + z;
		//}

		//static int Sum(int x = 0, int y = 0)
		//{

		//	return x + y;
		//}


		static void Print(int x)
		{
			Console.WriteLine(x);
		}

		static void Print(string x)
		{
			Console.WriteLine(x);
		}
		



		//static void SayHello(string inputName, string inputLastName, int innputAge)
		//{
		//	Console.WriteLine($"Hello {inputName} {inputLastName} - {innputAge}");
		//}


		//static void Print()
		//{
		//	string lang = Console.ReadLine();   // "EN"

		//	if (lang == "GE")
		//	{
		//		string text = "Gamarjoba";
		//		foreach (var item in text)
		//		{
		//			Console.WriteLine(item);
		//		}
		//	}
		//	else
		//	{
		//		string text = "Hello";
		//		foreach (var item in text)
		//		{
		//			Console.WriteLine(item);
		//		}
		//	}

		//}



	}
}
