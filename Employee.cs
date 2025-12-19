using System;

namespace OperatorsAssignment
{
    class Employee
    {
        // employee id
        public int Id { get; set; }

        // first name
        public string FirstName { get; set; }

        // last name
        public string LastName { get; set; }

        // compare
        public static bool operator ==(Employee emp1, Employee emp2)
        {
            // if both are null, they are equal
            if (ReferenceEquals(emp1, emp2))
                return true;

            // if one is null, they are not equal
            if (ReferenceEquals(emp1, null) || ReferenceEquals(emp2, null))
                return false;

            // compare ids
            return emp1.Id == emp2.Id;
        }

        //must be done with ==
        public static bool operator !=(Employee emp1, Employee emp2)
        {
            return !(emp1 == emp2);
        }

        // overriding Equals because we overloaded ==
        public override bool Equals(object obj)
        {
            Employee other = obj as Employee;
            if (other == null)
                return false;

            return this.Id == other.Id;
        }

        // overriding GetHashCode
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
