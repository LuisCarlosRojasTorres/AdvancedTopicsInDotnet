## Theory

### What is it?
- It holds references to methods with the **same signature** (same arguments and return type).
      
### What is its purpose?
- To define **callback methods**
    - You can pass a method as arguments to other methods using `delegates`.
     
### Important Concepts
- It is define using the following syntax `delegate <type> <MethodName>(<Type1> t1, <Type2> t2...)`   

### How to use
-  Create a delegate:

``` cs 
delegate void DummyDelegate(string input);
```
- Create a method with same signature

``` cs 
// This method has same signature as DummyDelegate
static void SayHello(string x)
{
    Console.WriteLine($" - Hi {x}");
}

// This method has same signature as DummyDelegate
static void SayBye(string x)
{
    Console.WriteLine($" - Bye {x}");
}
```

- (Optional) Create a method which accepts a `delegate` as an argument.

``` cs
//This method has a DummyDelegate as an argument so it can receive SayHello
// and SayBye methods as arguments.
static void Greetings(List<string> names, DummyDelegate dummyDelegate)
{
    var results = new List<int>();

    foreach (var name in names)
    {
        dummyDelegate(name);
    }
}
```

#### Initialization1 

``` cs 
// Assign method
DummyDelegate dummyDelegate = new DummyDelegate(SayHello);
// To call the method referenced by the `delegate`
dummyDelegate.Invoke("Rufo");
/*
 It will return:
 - Hi Rufo
 */
```

#### Initialization2

``` cs 
// Assign method
DummyDelegate dummyDelegate = SayHello;
// To call the method referenced by the `delegate`
dummyDelegate("Rufo");
/*
 It will return:
 - Hi Rufo 
 */
```

#### Add a method to a Delegate
- for first method use `=` e.g. `dummyDelegate = SayHello`
- for the other use `+=` e.g. `dummyDelegate += SayBye`

#### Remove a method from Delegate
- use `-=` e.g. `dummyDelegate -= SayHello`

#### Delegate as an argument of a method
- A powerful feature indeed!

``` cs 
//To call the method...
var names = new List<string> { "Luis", "Jessyca", "Lobo", "Rufa"};
Greetings(names, SayHello);
/*
 Greetings will return:
 - Hi Luis
 - Hi Jessyca
 - Hi Lobo
 - Hi Rufa
```

- A `delegate` can reference more than one method. So `Greetings` will call all of them.

``` cs
//Use3: Two methods called attached to the same delegate.
// dummyDelegate references to SayHello
dummyDelegate += SayBye;
// dummyDelegate now references to SayHello and SayGoodbye
Greetings(names, dummyDelegate);
/*
 Greetings will return:
 - Hi Luis
 - Bye Luis
 - Hi Jessyca
 - Bye Jessyca
 - Hi Lobo
 - Bye Lobo
 - Hi Rufa
 - Bye Rufa
 */
```
## Source code
``` cs
using S01DelegatesAndEvents;

static void SayHello(string x)
{
    Console.WriteLine($" - Hi {x}");
}

// This method has same signature as DummyDelegate
static void SayBye(string x)
{
    Console.WriteLine($" - Bye {x}");
}

//This method has a DummyDelegate as an argument so it can receive SayHello
// and SayBye methods as arguments.
static void Greetings(List<string> names, DummyDelegate dummyDelegate)
{
    var results = new List<int>();

    foreach (var name in names)
    {
        dummyDelegate(name);
    }
}

//Use1: Delegates can be initialize like this:
DummyDelegate dummyDelegate = new DummyDelegate(SayHello);
dummyDelegate.Invoke("Rufo");

//Use1: Delegates can be initialize like this:
DummyDelegate dummyDelegate2 = SayBye;
dummyDelegate2("Rufo");

Console.WriteLine("------------");
//Use2: Methods can take delegates as arguments.
var names = new List<string> { "Luis", "Jessyca", "Lobo", "Rufa" };
Greetings(names, dummyDelegate);

Console.WriteLine("------------");
//Use3: Two methods called attached to the same delegate.
dummyDelegate += SayBye;
Greetings(names, dummyDelegate);

/*
 - Hi Rufo
 - Bye Rufo
 - Hi Luis
 - Hi Jessyca
 - Hi Lobo
 - Hi Rufa
------------
 - Hi Luis
 - Bye Luis
 - Hi Jessyca
 - Bye Jessyca
 - Hi Lobo
 - Bye Lobo
 - Hi Rufa
 - Bye Rufa
 */
```
