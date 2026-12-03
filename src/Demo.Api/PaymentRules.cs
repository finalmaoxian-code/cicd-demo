public static class PaymentRules
{
    public static bool IsValidAmount(decimal amount)
    {
        return amount >= 0;
    }
}