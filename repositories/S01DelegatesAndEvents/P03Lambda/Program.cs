using P03Lambda;

var square = (int x) =>
{
    return x * x;
};

DummyDelegate dummyDelegate = delegate (int x) { return square(x); };

Console.WriteLine(dummyDelegate(6)); // 36