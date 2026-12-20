using System.Text.Json;
using debra_project.ViewModels;

namespace debra_project.Services;

public static class SessionStore
{
    private const string CartKey = "shop.cart";
    private const string CheckoutKey = "shop.checkout";

    public static List<CartEntry> GetCart(ISession session)
    {
        string? value = session.GetString(CartKey);
        return value is null ? [] : JsonSerializer.Deserialize<List<CartEntry>>(value)
            ?? throw new InvalidOperationException("The saved cart could not be read.");
    }

    public static void SaveCart(ISession session, List<CartEntry> cart) =>
        session.SetString(CartKey, JsonSerializer.Serialize(cart));

    public static void ClearCart(ISession session) => session.Remove(CartKey);

    public static CheckoutDraft? GetCheckout(ISession session)
    {
        string? value = session.GetString(CheckoutKey);
        return value is null ? null : JsonSerializer.Deserialize<CheckoutDraft>(value)
            ?? throw new InvalidOperationException("The saved checkout information could not be read.");
    }

    public static void SaveCheckout(ISession session, CheckoutDraft draft) =>
        session.SetString(CheckoutKey, JsonSerializer.Serialize(draft));

    public static void ClearCheckout(ISession session) => session.Remove(CheckoutKey);
}
