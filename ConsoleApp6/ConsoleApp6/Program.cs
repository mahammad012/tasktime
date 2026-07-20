int[] ages={10,18,20,22,26,30};
int aim = 20;
int noindex = -1;
for (int i = 0; i < ages.Length; i++)
{
    if (ages[i] == aim)
        {
        noindex = i;
        break;
        }
}
Console.WriteLine(noindex);

