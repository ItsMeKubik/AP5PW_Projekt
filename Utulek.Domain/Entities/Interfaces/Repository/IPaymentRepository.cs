namespace Utulek.Domain.Entities.Interfaces.Repository;

public interface IPaymentRepository : IRepository<Payment>
{
    int GetTotalSuccessfulPaymentsAmount();
}