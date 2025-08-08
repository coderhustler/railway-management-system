using System.Collections.Generic;
using System.Threading.Tasks;
using RailWayManager.Models;
using RailWayManager.Dtos;

namespace RailWayManager.Interface
{
    public interface IPaymentService
    {
        Task<Payment> GetPaymentByIdAsync(int paymentId);
        Task<List<Payment>> GetAllPaymentsAsync();
        Task<PaymentCompleteResponse> CompletePaymentAsync(PaymentDto paymentDto);
    }
}
