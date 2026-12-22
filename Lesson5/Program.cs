namespace Lesson5
{
	internal class Program
	{
		static void Main(string[] args)
		{


			#region hw

			//task1
			//გააკეთე კონსოლიდან შემოყვანილი რიცხვის გამრავლების ტაბულის ერთი ბლოკი. (ათის ნამრავლის ჩათვლით)
			//შესაყვანი სატესტო მონაცემი: 13
			//მოსალოდნელი შედეგი:
			//13 * 1 = 13 13 * 2 = 26.........
			//13 * 10 = 130


			//code


			//task2
			//დაწერეთ პროგრამა რომელიც კონსოლიდან წაკითხულ რიცხვამდე
			//დააჯამებს ყველა ლუწ რიცხვს და პასუხი
			//გამოიტანეთ კონსოლში


			// 4 მდე


			//task3

			//	დაწერეთ პროგრამა რომელიც აირჩევს რენდომულ რიცხვს.
			//მომხმარებელმა შემოიყვანოს კონსოლიდან რიცხვი
			//მანამ არ გამოიცნობს არჩეულ რენდომულ რიცხვს.


			//Random.Next();  // 


			//Console.WriteLine(int.MinValue);
			//Console.WriteLine(int.MaxValue);



			//int randomNumber = Random.Shared.Next(1,11);

			//Console.WriteLine("Enter number");
			//bool isValid = int.TryParse(Console.ReadLine(), out int userNumber);


			//while (!isValid || randomNumber!= userNumber)
			//{
			//	Console.WriteLine("try again");
			//	isValid = int.TryParse(Console.ReadLine(), out userNumber);
			//}


			#endregion


			#region array
			//string user1Name = "John";
			//string user2Name = "dssf";

			//Console.WriteLine(user1Name);


			//int x = 10;
			//int y = 20;
			//int z = 30;


			//int[] numbers = [40, 10, 20, 30];

			//Array.Sort(numbers);
			//Array.Reverse(numbers);
			//Console.WriteLine();

			//int[] nums = new int[5];  // [0,0,0,0,0]
			//string[] names = new string[5];  //[null, null, null, null, null]
			//bool[]  bools = new bool[2];  // [false,false]


			//Array.Resize(ref numbers, 4);
			//numbers[3] = 1;



			//0   1   2

			//Console.WriteLine(numbers[0]); // 10
			//Console.WriteLine(numbers[numbers.Length-1]);

			//int[] nums = { 1, 2, 3 };

			//foreach (var item in numbers)
			//{
			//	Console.WriteLine(item);
			//}

			//for (int i = 0; i < numbers.Length/2; i++)
			//{
			//	Console.WriteLine(numbers[i]);
			//}



			#endregion

			#region 2dArray

			//2D   jagged
			//int[][] twoDArray = [
			//	            [10,20,15],
			//	            [5,6,7,8],
			//	            [10,11,15,16,20,30]
			//                    ];

			//Console.WriteLine(twoDArray[0][0]);  // 10
			//Console.WriteLine(twoDArray[2][0]);

			//int sum = 0;

			//foreach (var item in twoDArray)
			//{
			//	Console.WriteLine(item);    //   [10,20,15],
			//	int prifeForItem = 0;
			//	foreach (var price in item)
			//	{
			//		Console.WriteLine(price);  //6
			//		sum += price;  //45
			//		prifeForItem += price;
			//		// sum
			//	}
			//	Console.WriteLine(prifeForItem);
			//}


			//Console.WriteLine(sum);
			//

			//int[][] empty = new int[5][];
			//empty[0] = [20, 30, 60];
			//empty[1] = [50, 30, 60, 70];



			//[
			//	[10,20],
			//	[11,20],
			//	[15,30]
			//]



			#endregion

			//[]

			//HashSet<int>  numbers = new() { 1, 20, 30, 1,20 };

			//int[] nums = [10, 30, 60, 60, 60, 20];

			//nums.ToHashSet();
			//numbers.ToArray();


			 //FiFo
		 //   Queue<string> line = new();

			//line.Enqueue("John");
			//line.Enqueue("Jane");
			//line.Enqueue("George");
		

			//Console.WriteLine(line.Peek()); // "John"
			//line.Dequeue();
			//Console.WriteLine(line.Peek()); // "Jane"
			//line.Dequeue();

			//foreach (var client in line)
			//{
			//	Console.WriteLine(client);
			//}


			//Queue<int> lineSystem = new();
			//Console.WriteLine("Enter x to exit or any key to continue");
			//string exit = Console.ReadLine();
			//int count = 0;

			//while (exit != "x")
			//{
			//	exit = Console.ReadLine();
			//	count++;
			//	lineSystem.Enqueue(count);
			//	Console.WriteLine($"your line number is {count}");
			//}


			//foreach (var item in lineSystem)
			//{
			//	Console.WriteLine(item);
			//}


			//LiFo
			Stack<string> websites = new();

			websites.Push("Google");
			websites.Push("Youtube");
			websites.Push("Teams");

			Console.WriteLine(websites.Peek());

			websites.Pop();
			websites.Push("Zoomer");
			Console.WriteLine(websites.Peek());

			foreach (var item in websites)
			{
				Console.WriteLine(item);
			}

			// LINQ

		}
	}
}
