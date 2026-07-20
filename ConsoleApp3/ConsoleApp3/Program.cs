int[] ages={8,9,10,6,7,20};
int min = ages[0];
int max = ages[0];
for (int i = 1; i < ages.Length; i++)
{
    if (ages[i] > max)
        max = ages[i];
    if (min>ages[i])
    {
        min = ages[i];
    }
}
Console.WriteLine(min+max);