/// <summary>
/// Represents an employee and defines equality based on the employee ID.
/// </summary>
public class Employee
{
    /// <summary>
    /// Gets or sets the employee's unique identifier.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the employee's first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the employee's last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Determines whether two employees have the same ID, handling null references safely.
    /// </summary>
    /// <param name="left">The first employee to compare.</param>
    /// <param name="right">The second employee to compare.</param>
    /// <returns>True when both references are null or both employees have the same ID.</returns>
    public static bool operator ==(Employee? left, Employee? right)
    {
        // Treat identical references, including two null references, as equal.
        if (ReferenceEquals(left, right))
        {
            return true;
        }

        // Treat a single null reference as unequal to a non-null employee.
        if (left is null || right is null)
        {
            return false;
        }

        // Compare only IDs, as required for employee equality.
        return left.Id == right.Id;
    }

    /// <summary>
    /// Determines whether two employees have different IDs.
    /// </summary>
    /// <param name="left">The first employee to compare.</param>
    /// <param name="right">The second employee to compare.</param>
    /// <returns>True when the employees are not equal by ID.</returns>
    public static bool operator !=(Employee? left, Employee? right)
    {
        // Define inequality as the logical opposite of the paired equality operator.
        return !(left == right);
    }

    /// <summary>
    /// Determines whether this object is an employee with the same ID.
    /// </summary>
    /// <param name="obj">The object to compare with this employee.</param>
    /// <returns>True when the object is an employee with the same ID.</returns>
    public override bool Equals(object? obj)
    {
        // Reuse the ID-based equality operator for object equality.
        return obj is Employee employee && this == employee;
    }

    /// <summary>
    /// Returns a hash code based on the employee ID.
    /// </summary>
    /// <returns>The hash code for this employee's ID.</returns>
    public override int GetHashCode()
    {
        // Keep the hash code consistent with equality, which compares IDs.
        return Id.GetHashCode();
    }
}
