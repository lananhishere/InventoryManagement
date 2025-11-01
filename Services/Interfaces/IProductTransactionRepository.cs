using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IProductTransactionRepository
    {
        Task<IEnumerable<ProductTransaction>> GetProductTransactionsAsync(string productName, DateTime? dateFrom, DateTime? dateTo, ProductTransactionType? transactionType);
        Task ProduceAsync(string productionNumber, Product product, int quantity, double unitPrice, string doneBy, double? actualUnitCost = null);
        Task SellAsync(string salesOrderNumber, Product product, int quantity, double unitPrice, string doneBy);
    }
}

