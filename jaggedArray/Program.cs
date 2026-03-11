// Jagged Arrays
int[][] jaggedArr = new int[3][];

jaggedArr[0] = new int[2] { 1, 2 };
jaggedArr[1] = new int[3] { 10, 20, 30 };
jaggedArr[2] = new int[4] { 100, 200, 300, 400 };

Console.WriteLine("Printing Jagged Arrays");

for (int i = 0; i < jaggedArr.Length; i++)
{
    for (int j = 0; j < jaggedArr[i].Length; j++)
    {
        Console.Write(jaggedArr[i][j] + "\t");
    }
    Console.WriteLine();
}

Console.ReadLine();