class Product
{
    private string _name;
    private int _id;
    private double _unitPrice;
    private int _quantity;

    public Product(string name, int id, double unitPrice, int quantity)
    {
        _name = name;
        _id = id;
        _unitPrice = unitPrice;
        _quantity = quantity;
    }

    public double TotalProductCost()
    {
        double totalCost = _unitPrice * _quantity;
        return totalCost;
    }

    public string PackingLabel()
    {
        return $"{_id}: {_name}";
    }
}