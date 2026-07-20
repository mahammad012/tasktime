int[] ages={10,20,15,3,30};
int min = ages[0];
for (int i = 0; i < ages.Length; i++)
{
    if(ages[i] < min)
       min = ages[i];
}
Console.WriteLine(min);