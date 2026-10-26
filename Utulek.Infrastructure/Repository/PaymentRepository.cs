using Utulek.Domain.Entities;
using Utulek.Domain.Entities.Interfaces.Repository;

namespace Utulek.Infrastructure.Repository
{
    public class PaymentRepository : Repository<Payment>, IPaymentRepository
    {
        public PaymentRepository(UtulekDbContext context) : base(context)
        {
        }
    }
}