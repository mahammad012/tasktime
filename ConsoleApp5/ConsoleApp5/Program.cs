int a = 32078;
int count = 0;
if (a==0)
    Console.WriteLine(1);
else
{
    while (a > 0)
        {
        a=a/10;
        count++;
        }
    Console.WriteLine(count);
}

                                                    