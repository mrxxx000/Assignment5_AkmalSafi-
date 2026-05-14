namespace Assignment5
{
    public class Participant
    {
        // Private fields
        private string firstName;
        private string lastName;
        private Address address;

        // Public properties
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

        public Address Address
        {
            get { return address; }
            set { address = value; }
        }

        // Constructor
        public Participant(string firstName, string lastName, Address address)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.address = address;
        }

        // ToString method
        public override string ToString()
        {
            return $"{firstName} {lastName}, {address.ToString()}";
        }
    }
}
