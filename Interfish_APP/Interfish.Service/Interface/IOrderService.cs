using Interfish.Domain;
using Interfish.Domain.Domain;


namespace Interfish.Web.Service.Interface
{
    public interface IOrderService
    {
        List<Order> GetAllOrders();
        Order GetDetailsForOrder(BaseEntity id);
    }
}
