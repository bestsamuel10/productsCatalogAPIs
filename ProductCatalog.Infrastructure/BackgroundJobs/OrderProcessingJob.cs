namespace ProductCatalog.Infrastructure.BackgroundJobs
{
    public class OrderProcessingJob
    {
        public Task ExecuteAsync(Guid orderId)
        {
            // Simulate sending confirmation email or updating inventory
            Console.WriteLine($"Processing order {orderId}");
            return Task.CompletedTask;
        }
    }
}
