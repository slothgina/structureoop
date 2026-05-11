public class Person
{
    // Private fields
    private string firstName;
    private string lastName;
    private int age;

    // Public properties with getters and setters
    public string FirstName
    {
        get { return firstName; }
        set { firstName = value; }
    }

    public string LastName
    {
        get { return lastName; }
        set { lastName = value; }
    }

    public int Age
    {
        get { return age; }
        set
        {
            if (value >= 0)
            {
                age = value;
            }
            else
            {
                throw new ArgumentException("Age can't be negative");
            }
        }
    }

    // Public method
    public void Introduce()
    {
        Console.WriteLine($"Hi, I'm {FirstName} {LastName}, and I'm {Age} years old.");
    }
}
/*In this example:

The fields firstName, lastName, and age are private, meaning they can't be accessed directly from outside the class.
Public properties FirstName, LastName, and Age provide controlled access to the private fields.
The Age property includes validation logic to ensure that the age can't be set to a negative value.
The Introduce method provides a way to interact with the object's data without exposing the internal implementation details.*/
/*Class lifecycle
In a C# application, the lifecycle of a class involves several stages from its definition to its eventual destruction. The lifecycle of a class includes the following steps:

Class Definition: Define the class with its members.
Compilation: Compile the class into IL code.
Loading: Load the assembly into memory.
Instantiation: Create an instance of the class.
Initialization: Initialize the object's fields and properties.
Usage: Use the object in the application.
Garbage Collection: Reclaim the object's memory when it's no longer needed.
Destruction: Execute cleanup logic and release memory.
Here's an example that includes as explanation of each step in the lifecycle of a class:

Class Definition

Definition: A class is defined in the source code with its properties, methods, and other members.

For example:*/
public class Person
{
    // auto-implemented properties for name and age
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }

    // method to introduce the person
    public void Introduce()
    {
        Console.WriteLine($"Hi, I'm {FirstName} {LastName}, and I'm {Age} years old.");
    }
}
/*Compilation

Compilation: The source code is compiled into an intermediate language (IL) by the C# compiler. The IL code is stored in an assembly (DLL or EXE file).

For example: The Person class is compiled into IL code and included in the assembly.

Loading

Loading: When the application runs, the Common Language Runtime (CLR) loads the assembly into memory.

For example: The assembly containing the Person class is loaded into memory by the CLR.

Instantiation

Instantiation: An instance of the class is created using the new keyword. The constructor of the class is called to initialize the object.

For example:*/
Person person1 = new Person { FirstName = "Tim", LastName = "Shao", Age = 25 };

/*Initialization

Initialization: The constructor initializes the object's fields and properties. Any initialization logic defined in the constructor is executed.

Example: The Person object person1 is initialized with the specified values for FirstName, LastName, and Age.

Usage

Usage: The object is used in the application. Methods and properties of the object are accessed and modified as needed.

For example:*/
person1.Introduce();

/*Garbage Collection

Garbage Collection: When the object is no longer needed and there are no references to it, the garbage collector (GC) reclaims the memory used by the object. The destructor (finalizer) is called if it's defined.

Example: If person1 is no longer referenced anywhere in the code, the GC will eventually reclaim its memory.

Destruction

Destruction: The object's memory is released, and any cleanup logic defined in the destructor (the finalizer if one is specified) is executed.

Example: The Person object person1 is destroyed, and its memory is reclaimed by the GC.*/

