int[] array = { 1, 0, 0, 0, 1, 0, 0, 0 };
Console.WriteLine("How many flowers would you like to plant");
int input = Convert.ToInt32(Console.ReadLine());
int t = 0;
for (int i = 0; i < array.Length; i++)
{
    bool left = i == 0 || array[i - 1] == 0;// this is how i start my left pointer first it checks if i am starting my loop if i is not 0 it will progress
    bool right = i == array.Length - 1 || array[i + 1] == 0; // this works oppositly to stop from going out of bounds with the first part.

    if (left && right && array[i] == 0)
    {
        array[i] = 1;
        // Removing this shows number of possible plantable spots. for instance the 2 zero's at the end
        t++;

    }

}
if (input <= t)
    Console.WriteLine(true);
else Console.WriteLine(false);