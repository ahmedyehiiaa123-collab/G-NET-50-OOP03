
// ======================================
// Q1 : Identify the type of relationship
// ======================================

// a) A University has Departments. If the university is closed,
// the departments no longer exist.

//Answer: Composition
//Reason: Departments cannot exist without the university.


//// b) A Driver uses a Car. The driver does not own the car.

//Answer: Association
//Reason: The driver only uses the car, but the car exists independently.


//// c) A Dog is an Animal.

//Answer: Inheritance
//Reason: Dog is a type of Animal.


//// d) A Team has Players. If the team is deleted,
//// the players still exist.

//Answer: Aggregation
//Reason: Players can exist even if the team is removed.


//// e) A method receives a Logger as a parameter
//// and calls it inside the method only.

//Answer: Dependency
//Reason: The method temporarily depends on Logger
// ========================================
// Q2 : Access Modifiers and Sealed Keyword
// ========================================

// a) A parent class has a protected field.
// Can a child class in a different assembly access it?

// ========================================
// Q2 : Access Modifiers and Sealed Keyword
// ========================================

// a) A parent class has a protected field.
// Can a child class in a different assembly access it?
//Answer: Yes.
//A derived class can access protected members even if it is in another assembly.

//// What about accessing it through an object instance from outside?

//Answer: No.
//Protected members cannot be accessed using an object outside the class hierarchy.


//// b) Difference between protected internal and private protected

//protected internal
//Accessible from:
//1) Any class in the same assembly
//2) Derived classes even if they are in another assembly

//private protected
//Accessible only from:
//Derived classes inside the same assembly


//// c) What does sealed do?

//sealed class:
//Prevents other classes from inheriting from this class.

//sealed method:
//Prevents a derived class from overriding that method again.


//// d) Can we create an object from a sealed class using new?

//Answer: Yes.

//Reason:
//sealed only prevents inheritance, but it does not stop creating objects.
