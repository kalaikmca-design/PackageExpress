// Create the first employee with an ID and personal name details.
Employee employee1 = new Employee
{
    Id = 101,
    FirstName = "Alex",
    LastName = "Morgan"
};

// Create a second employee with the same ID but different name details.
Employee employee2 = new Employee
{
    Id = 101,
    FirstName = "Taylor",
    LastName = "Reed"
};

// Compare the employees by ID using the overloaded equality operator and display the result.
Console.WriteLine($"employee1 == employee2: {employee1 == employee2}");

// Compare the employees by ID using the paired inequality operator and display the result.
Console.WriteLine($"employee1 != employee2: {employee1 != employee2}");
