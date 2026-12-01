Random random = new Random();
int[] array = new int[10];
for (int i = 0; i < array.Length; i++)
    array[i] = random.Next(0, 99);

ArrayPrint(array);
//ArrayReverce(array);
ArrayShiftLeft(array);
ArrayPrint(array);



void ArrayShiftLeft(int[] array, int steps = 1)
{
    //steps = steps % array.Length;
    steps %= array.Length;

    for(int s = 0; s < steps; s++)
    {
        int temp = array[0];
        for (int i = 0; i < array.Length - 1; i++)
            array[i] = array[i + 1];
        array[array.Length - 1] = temp;
    }
}
void ArrayReverce(int[] array)
{
    for (int i = 0; i < array.Length / 2; i++)
    {
        int temp = array[i];
        array[i] = array[array.Length - 1 - i];
        array[array.Length - 1 - i] = temp;
    }
}
void ArrayPrint(int[] array)
{
    //for (int i = 0; i < array.Length; i++)
    //    Console.Write($"{ array[i] } ");
    foreach(int item in array)
        Console.Write($"{ item } ");
    Console.WriteLine();
}