
using System.Reflection.Metadata.Ecma335;

namespace ExpenseTracker;

public static class BudgetRules
{
    public const decimal MaxAmount = 1_000_000m;     
    public const decimal NearLimitFraction = 0.10m; 

    
    public static decimal ValidateAmount(decimal amount)
    {
       
        if (amount <= 0 || amount > MaxAmount)
        {
            throw new InvalidExpenseException($"Amount cannot be equal to or less than zero, or more than 1,000,000");
        }
        return decimal.Round(amount, 2);
    }

    
    public static string ClassifyAmount(decimal amount)
    {

        if (amount <= 0)
        {
            throw new InvalidExpenseException("Amount cannot be less than or equals to zero");
        }
        string band = amount switch
        {
            < 10 => "Micro",
            < 50 => "Small",
            < 200 => "Medium",
            _ => "Large",
        };
        return band;
    }

    public static string? NormalizeCategory(string? input)
    {
        if (input == null)
            return null;

        string? category = input.Trim().ToLower() switch
        {
            "food" or "f" => "Food",
            "transport" or "t" => "Transport",
            "utilities" or "u" => "Utilities",
            "entertainment" or "e" => "Entertainment",
            "other" or "o" => "Other",
            _ => null
        };
        return category;
    }

    
    public static string BudgetStatus(decimal remaining, decimal monthlyLimit)
    {
        if (monthlyLimit <= 0)
        {
            throw new InvalidExpenseException("monthly limit cannot be zero");
        }
        decimal limitleft = monthlyLimit * NearLimitFraction;
        string budgetStatus = remaining switch
        {
            < 0 => "OVER BUDGET",
            var r when r < limitleft => "Almost out",
            _ => "On track"

        };
        return budgetStatus;

    }

   
    public static string FormatCurrency(decimal amount)
    {
        if (amount <= 0)
        {
            throw new InvalidExpenseException("amount cannot be zero");
        }
        return FormatCurrency(amount, "$");
        

    }

    
    public static string FormatCurrency(decimal amount, string currencySymbol)
    {
        if (amount <= 0)
        {
            throw new InvalidExpenseException("amount cannot be zero");
        }
        return $"{currencySymbol}{amount.ToString("0.00")}";
        
    }
}


public sealed class InvalidExpenseException(string message) : Exception(message);
