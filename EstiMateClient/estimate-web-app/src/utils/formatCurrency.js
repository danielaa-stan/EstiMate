export const formatCurrency = (amount, currencyCode = 'EUR') => {
    // use Intl.NumberFormat to format currency in Ukrainian locale
    return new Intl.NumberFormat('en-US', {
        style: 'currency',
        currency: currencyCode,
        minimumFractionDigits: 2, // 2 digits after decimal
    }).format(amount);
};