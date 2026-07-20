int a = 8;
if (a <= 0)
{
    Console.WriteLine("quvveti deyl");
}
else
{
    while (a%2==0)
    {
        a = a / 2;
    }

    if (a == 1)
    {
        Console.WriteLine("quvvetidir");
    }
    else
        {
        Console.WriteLine("quvveti deyl");
        }
}