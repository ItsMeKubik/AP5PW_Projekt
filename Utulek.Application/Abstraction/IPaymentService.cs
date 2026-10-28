using System.Collections.Generic;
using Utulek.Domain.Entities;

namespace Utulek.Application.Abstraction;

public interface IPaymentService
{
    IEnumerable<Payment> GetAllPayments(string? includeProperties = null);
    Payment? GetPaymentById(int id);
    void AddPayment(Payment payment);
    void UpdatePayment(Payment payment);
    void DeletePayment(int id);
    int GetTotalSuccessfulPaymentsAmount();
}