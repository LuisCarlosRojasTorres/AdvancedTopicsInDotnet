## Theory

### How to use: with parameters

1. Create a class with inherits from `EventArgs` e.g. `DummyEventArgs`

``` cs
class DummyEventArgs : EventArgs
{
    public string stringVar { get; set; }
    public int intVar { get; set; }
}
```

2. Create a publisher class with an `EventHandler` and `DummyEventArgs` type:
  

``` cs 
class DummyPublisherWithData
{
    //The delegate declaration follows the signature from the previous section
    public event EventHandler<DummyEventArgs> dummyEvent;

    //THe Dummy method now has parameters
    public void DummyMethod(string dummyString, int dummyInt)
    {
        Console.WriteLine(" - DummyMethod with data");
        
        // If there are methods referenced in the delegate:
        // Otherwise nothing happens
        if(dummyEvent != null)
        {
            dummyEvent(this, new DummyEventArgs { stringVar = dummyString, intVar = dummyInt });
        }
    }
}
```

3. Create a subscriber class with a method with the same signature of the `EventHandler`

``` cs 
class DummySubscriberWithData
{
    //Same EventHandler signature
    public static void SubscriberMethod(object sender, EventArgs e)
    {
        Console.WriteLine($" - SubscriberMethod");
        Console.WriteLine($"    - stringVar field: {e.stringVar}");
        Console.WriteLine($"    - intVar field: {e.intVar}");
    }
}
```

4. Reference the `SubscriberMethod` to `EventHandler` delegate:

``` cs 
class Program
{
    static void Main(string[] args)
    {
        var dummyPublisher = new DummyPublisherWithData();

        // Reference to EventHandler delegate
        dummyPublisher.dummyEvent += DummySubscriber.SubscriberMethod;        

        //Raise the event with PARAMETERS
        int dummyInt = 10;
        string dummyString = "DummyString value";
        dummyPublisher.DummyMethod(dummyString, dummyInt);
    }
}
```

## Source code
