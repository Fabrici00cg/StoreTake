using StoreIntakeApp.Models;

namespace StoreIntakeApp.Services;

public static class ValidationService
{
    public static List<string> Validate(OrderEntry entry)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(entry.CustomerName))
            errors.Add("Customer name is required.");

        if (string.IsNullOrWhiteSpace(entry.ProductName))
            errors.Add("Product name is required.");

        if (string.IsNullOrWhiteSpace(entry.Category))
            errors.Add("Category is required.");

        if (entry.Quantity <= 0)
            errors.Add("Quantity must be greater than 0.");

        if (entry.OrderDate > DateTime.Now.AddDays(30))
            errors.Add("Order date is too far in the future.");

        return errors;
    }
}

