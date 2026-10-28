using System.Collections.Generic;
using Utulek.Application.Abstraction;
using Utulek.Domain.Entities;
using Utulek.Domain.Entities.Interfaces.Repository;

namespace Utulek.Application.Implementation
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;

        public PaymentService(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }

        public IEnumerable<Payment> GetAllPayments(string? includeProperties = null)
        {
            return _paymentRepository.GetAll(includeProperties);
        }

        public Payment? GetPaymentById(int id)
        {
            return _paymentRepository.GetById(id);
        }

        public void AddPayment(Payment payment)
        {
            _paymentRepository.Add(payment);
        }

        public void UpdatePayment(Payment payment)
        {
            _paymentRepository.Update(payment);
        }

        public void DeletePayment(int id)
        {
            _paymentRepository.Delete(id);
        }

        public int GetTotalSuccessfulPaymentsAmount()
        {
            return _paymentRepository.GetTotalSuccessfulPaymentsAmount();
        }
    }
}