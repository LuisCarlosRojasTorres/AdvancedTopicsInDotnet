## Theory

### What is it?
- Events are something that occurs in a program.
  - An `event` has an encapsulated `delegate`.
        
### What is its purpose?
- Events allow a class or object to notify other classes or objects when something occurs.
      
### Important Concepts
- Publisher: The class that raises (or sends) the event.
- Subscriber: The classes that receive (or handle) the event are called subscribers. 
  - EventHandler: the method of the classes that handle the event.

- The signature of the `EventHandler` is the following:
``` cs 
//This signature shall be followed by the subscriber methods.
public delegate void EventHandler(object sender, EventArgs e);
```
- The `EventHandler` in the `Publisher` class is the following:
``` cs 
public event EventHandler dummyEvent;
```

### How to use: without parameters
1. Create a publisher class with an `EventHandler`:
  - `EventArgs.Empty` provides a value to use with an event that does not have event data.

``` cs 
class DummyPublisher
{
    public event EventHandler dummyEvent;

    public void DummyMethod()
    {
        Console.WriteLine(" - DummyMethod");
        
        // If there are methods referenced in the delegate:
        // Otherwise nothing happens
        if(dummyEvent != null)
        {
            dummyEvent(this, EventArgs.Empty);
        }
    }
}
```

2. Create a subscriber class with a method with the same signature of the `EventHandler`

``` cs 
class DummySubscriber
{
    //Same EventHandler signature
    public static void SubscriberMethod(object sender, EventArgs e)
    {
        Console.WriteLine($" - SubscriberMethod");
    }
}
```

3. Reference the `SubscriberMethod` to `EventHandler` delegate:

``` cs 
class Program
{
    static void Main(string[] args)
    {
        var dummyPublisher = new DummyPublisher();

        // Reference to EventHandler delegate
        dummyPublisher.dummyEvent += DummySubscriber.SubscriberMethod;        

        //Raise the event
        dummyPublisher.DummyMethod();
    }
}
```

## Source code

``` cs 
class Order
{
    public event EventHandler OnCreated;

    public void Create()
    {
        Console.WriteLine("Order created");

        if (OnCreated != null)
        {
            OnCreated(this, EventArgs.Empty);
        }
    }
}

class Email
{
    //public delegate void EventHandler(object sender, EventArgs e);
    public static void Send(object sender, EventArgs e)
    {
        Console.WriteLine($"Send an email");
    }
}

class SMS
{
    //public delegate void EventHandler(object sender, EventArgs e);
    public static void Send(object sender, EventArgs e)
    {
        Console.WriteLine($"Send an SMS");
    }
}

class Program
{
    static void Main(string[] args)
    {
        var order = new Order();

        order.OnCreated += Email.Send;
        order.OnCreated += SMS.Send;

        order.Create();
    }
}
```