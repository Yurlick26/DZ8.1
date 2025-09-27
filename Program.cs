
//Task 1  

int[] arr = { 5, 9, 2, 11, 7 };
Array.Sort(arr);
Console.WriteLine("The second largest: " + arr[arr.Length - 2]);



//Task 2



//int[,] arr = { { 3, 1 }, { 4, 2 } };
//int rows = arr.GetLength(0);
//int cols = arr.GetLength(1);

//int[] flat = new int[rows * cols];
//int k = 0;


//for (int i = 0; i < rows; i++)
//    for (int j = 0; j < cols; j++)
//        flat[k++] = arr[i, j];

//Array.Sort(flat); 

//k = 0;
//for (int i = 0; i < rows; i++)
//    for (int j = 0; j < cols; j++)
//        arr[i, j] = flat[k++];


//for (int i = 0; i < rows; i++)
//{
//    for (int j = 0; j < cols; j++)
//        Console.Write(arr[i, j] + " ");
//    Console.WriteLine();
//}



//Task 3


//int[] arr = { 1, 2, 3, 4, 5 };
//int index = 2; 

//int[] newArr = new int[arr.Length - 1];
//for (int i = 0, j = 0; i < arr.Length; i++)
//{
//    if (i == index) continue;
//    newArr[j++] = arr[i];
//}

//Console.WriteLine("After removal: " + string.Join(", ", newArr));


//Task 4


//int[,] arr = {
//    {1, 2, 3},
//    {4, 5, 6},
//    {7, 8, 9}
//};

//int sum = 0;
//for (int i = 0; i < arr.GetLength(0); i++)
//    sum += arr[i, i];

//Console.WriteLine(" Diagonal sum: " + sum);
