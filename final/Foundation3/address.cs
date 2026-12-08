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

    public string FullAddress()
    {
        return $"{_street}\n{_city}, {_stateOrProvince}\n{_country}\n";
    }
}