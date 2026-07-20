int[] ages = { 5, 8, 3, 9, 30};
int min = ages[0];
for (int i = 1; i < ages.Length; i++)
{
    if (min > ages[i]) 
    {
        min = ages[i];
    }
}
Console.WriteLine(min);
                    