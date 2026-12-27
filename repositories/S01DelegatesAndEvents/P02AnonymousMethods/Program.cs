using P02AnonymousMethods;

DummyDelegate dummyDelegate = delegate (int x) { return x * x; };

Console.WriteLine(dummyDelegate(5)); // 25
