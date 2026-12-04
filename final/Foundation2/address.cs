class Address
{
    private string _street;
    private string _city;
    private string _stateOrProvince;
    private string _country;

    public Address(string street, string city, string sp, string country)
    {
        _street = street;
        _city = city;
        _stateOrProvince = sp;
        _country = country;
    }

    public bool USAResident()
    {
        if (_country.ToLower() == "USA".ToLower() || _country.ToLower() == "United States of America".ToLower() || _country.ToLower() == "US".ToLower())
        {
            return true;
        }
        else {return false;}
    }

    public string FullAddress()
    {
        return $"{_street} \n {_city}, {_stateOrProvince} \n {_country}";
    }
}