class Order
{
    private List<Product> _products;
    private Customer _customer;

    public Order(List<Product> products, Customer customer)
    {
        _products = products;
        _customer = customer;
    }

    public double TotalPrice()
    {
        double totalCost = 0;

        foreach (Product product in _products)
        {
            totalCost += product.TotalProductCost();
        }

        if (_customer.USAResident() == true)
        {
            totalCost += 5.00;
        }
        else
        {
            totalCost += 35.00;
        }

        return totalCost;
    }

    public string PackingLabel()
    {
        string packingLabel = "";
        foreach (Product product in _products)
        {
            packingLabel += product.PackingLabel() + "\n";
        }
        return packingLabel;
    }

    public string ShippingLabel()
    {
        return _customer.GetShippingInfo();
    }
}