int sum = 0;
int[] ages = { 18, 22, 25, 28 };
for (int i = 0; i < ages.Length; i++)
{
    sum += ages[i];
}
Console.WriteLine(sum);