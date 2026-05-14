namespace Assignment5
{
    public class Address
    {
        // Private fields
        private string street;
        private string city;
        private string zipCode;
        private Countries country;

        // Public properties
        public string Street
        {
            get { return street; }
            set { street = value; }
        }

        public string City
        {
            get { return city; }
            set { city = value; }
        }

        public string ZipCode
        {
            get { return zipCode; }
            set { zipCode = value; }
        }

        public Countries Country
        {
            get { return country; }
            set { country = value; }
        }

        // Constructor
        public Address(string street, string city, string zipCode, Countries country)
        {
            this.street = street;
            this.city = city;
            this.zipCode = zipCode;
            this.country = country;
        }

        // ToString method
        public override string ToString()
        {
            return $"{street}, {zipCode} {city}, {country}";
        }
    }
}
