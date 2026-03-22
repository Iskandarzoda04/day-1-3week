using System;

 // List<string> fruits = new List<string> 
       // { 
            //"sеb", "nоk", "anor", "shaftoly", "ananas" 
       // };
//fruits.Add("Seb");
//fruits.Add("banan");
//fruits.Add("angur");
//fruits.Add("nok");
//oreach (var fruit in fruits)
//
//   Console.WriteLine(fruit);
// 
//
// Console.WriteLine("Shumorai  elementho: " + fruits.Count);

   
     //   Console.WriteLine("ruyxati elementho:");
       // foreach (string fruit in fruits)
       // {
         //   Console.WriteLine(fruit);
      //  }
       // System.Console.WriteLine("bad az remove kardan");
 //fruits.Remove("banan");
 // foreach (string fruit in fruits)
       // {
          //  Console.WriteLine(fruit);
       // }
    // List<string> newList = new List<string>(fruits);
//
    //    Console.WriteLine("after copy");
    //    foreach (var item in newList)
    //    {
    //        Console.WriteLine(item);
    //
    //    }

 //fruits.Clear();

       // Console.WriteLine("ryxat bad az clear kardan");
       // if (fruits.Count == 0)
        //{
           // Console.WriteLine("---------------------");
       // }

//fruits.Insert(0,"angur");
 //Console.WriteLine("ruxat  pas az Insert:");
       // foreach (var item in fruits)
       // {
       //     Console.WriteLine(item);
       // }
//fruits.RemoveAt(2);
 //Console.WriteLine("badi elementi  dyumro  xorij kardan");
      //  foreach (var item in fruits)
       // {
         //   Console.WriteLine(item);
       // }


//       if (fruits.Count == 0)
//{
//    Console.WriteLine("ryxat xoli hast.");
//}
//else
//{
//    Console.WriteLine("ryxat xoli nest.");
//}

//fruits.Sort();
   //foreach (var item in fruits)
        //{
           // Console.WriteLine(item);
       // }

       // fruits.Reverse();
  // foreach (var item in fruits)
       // {
           // Console.WriteLine(item);
       // }
       // Console.WriteLine(string.Join(", ", fruits));

       //List<string> fruitss = new List<string>();
//fruits.Add("gelos");
//fruits.Add("ananas");
//fruits.AddRange(fruitss);
//Console.WriteLine(string.Join(", ", fruits));


//int index =fruits.IndexOf("seb");
//System.Console.WriteLine(index);

//  fruits.RemoveAll(x => x.Length > 5);
//
//        int count = fruits.Count(x => x.StartsWith("а"));
//
//        fruits.Sort();
//        fruits.Reverse();
//
//        string natija = string.Join(", ", fruits);
//
//        Console.WriteLine("shumora: " + count);
//        Console.WriteLine("Ruyxat: " + natija);



//////////////////home taskk//-/-/-/-/-/-/-/-/-/-/-/--/-/-/-/
//task1
//List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
//int sum=numbers.Sum();
//Console.WriteLine("The sum of all the elements in the list is: " + sum);

//task2
//List<string> words = new List<string>{ "hello", "world", "!" };
//string concat=string.Join("", words);
//Console.WriteLine("The concatenated string is: " + concat);


//tasl3
//List<DateTime> dates = new List<DateTime>
//{
//new DateTime(2020, 10, 1),
///new DateTime(2022, 8, 15),
///new DateTime(2021, 4, 28)
//};
 // dates.Sort();
//Console.WriteLine("The sorted dates are:");
///foreach(DateTime date in dates)
//{
 //Console.WriteLine(date.ToShortDateString());
//}


//task4
//List<double> numbers = new List<double>{ 3.5, 2.7, 6.9, 1.2 };
//double average=numbers.Average();
//Console.WriteLine("The average value of all the elements in the list is: " + average);

//task5
//List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
//  List<int> evenNumbers = numbers.FindAll(x => x % 2 == 0);
//Console.WriteLine("The filtered numbers are:");
//foreach(int number in evenNumbers)
//{
// Console.WriteLine(number);
//}


//task6
//List<bool> values = new List<bool>{ true, true, true };
 //bool allTrue = values.All(x => x);
//Console.WriteLine("Are all the values in the list true? " + allTrue);

// 7
//  List<string> fruits = new List<string> 
//        { 
//            "sеb", "nоk", "anor", "shaftoly", "ananas" 
//        };
//
//        fruits.Remove("nоk");
//        
//
//       foreach (var item in fruits)
//        {
//           Console.WriteLine(item);
//       }

   List<string> fruits = new List<string>();

        
        fruits.Add("seb");
        fruits.Add("nok");
        fruits.Add("anor");


        foreach (var fruit in fruits)
        {
            Console.WriteLine(fruit);
        }