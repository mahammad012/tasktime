int aim = 2;
int[] ages={2,5,6,2,5,7,2,2};
int count = 0;
for (int i = 0; i < ages.Length; i++)
{
    if(ages[i] == aim )
    {
        count++;
    }
}
Console.WriteLine(count);