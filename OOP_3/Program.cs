Console.WriteLine("El GazaR...");

#region Theoretical Questions
//Q1 Overloading, Overriding, and Binding
//a) What is the difference between Method Overloading and Method Overriding?
// Overloading: same method name in the same class but with different parameters (number or type) defferent signatures. Resolved at compile time.
// Overriding: a child class redefines a virtual/abstract method from its parent with the same signature. Resolved at run time.

//b) What is the difference between Static Binding and Dynamic Binding?
// Static Binding (Early): the compiler decides which method to call at compile time, based on the variable's type. Examples: overloading 
// Dynamic Binding (Late): the method to call is decided at run time, based on the actual object's type. Example: virtual/override.


//Q2 Sealed Classes and Methods
//a) What is the purpose of the sealed keyword when applied to a class?
// It prevents any other class from inheriting from it

//b) What is the difference between a sealed class and a sealed method?
// Sealed class: no class can inherit from it at all.
// Sealed method: only that method can't be overridden again, but the class itself can still be inherited.

//c) Can a sealed method be overridden? Why?
// No, because sealed exists to stop further overriding. It can only be used together with override, so it ends the override chain at that level.

#endregion