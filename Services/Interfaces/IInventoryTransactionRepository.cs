using IMS.WebApp.Models;

namespace IMS.WebApp.Services.Interfaces
{
    public interface IInventoryTransactionRepository
    {
        Task<IEnumerable<InventoryTransaction>> GetInventoryTransactionsAsync(string inventoryName, DateTime? dateFrom, DateTime? dateTo, InventoryTransactionType? transactionType);
        Task ProduceAsync(string productionNumber, Inventory inventory, int quantity, double unitPrice, string doneBy);
        Task ConsumeAsync(string referenceNumber, Inventory inventory, int quantity, double unitPrice, string doneBy);
        Task PurchaseAsync(string poNumber, Inventory inventory, int quantity, double unitPrice, string doneBy);
    }
}

