using Utulek.Domain.Entities;
using Utulek.Domain.Entities.Interfaces.Repository;
using Utulek.Infrastructure.Database;

namespace Utulek.Infrastructure.Repository
{
    public class PaymentRepository : Repository<Payment>, IPaymentRepository
    {
        public PaymentRepository(UtulekDbContext context) : base(context)
        {
        }

        public int GetTotalSuccessfulPaymentsAmount()
        {
            return _context.Payments
            .Where(p => p.State == PaymentState.Paid)
            .Count();
        }
    }
}