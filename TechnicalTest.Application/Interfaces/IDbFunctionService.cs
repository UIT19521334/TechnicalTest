using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Application.Interfaces;

/**
 * Interface này định nghĩa các phương thức lọc phức tạp hoặc phụ thuộc vào database,
 * cho phép Application Layer yêu cầu lọc mà không cần biết cách lọc được triển khai như thế nào.
 */
public interface IBillFilterService
{
    /**
     * Áp dụng bộ lọc để lấy các hóa đơn đã xóa trong một khoảng thời gian nhất định.
     * @param query IQueryable đầu vào.
     * @param daysAgo Số ngày tính từ hôm nay.
     * @return IQueryable đã được áp dụng bộ lọc.
     */
    IQueryable<Bill> FilterDeletedBillsWithinDays(IQueryable<Bill> query, int daysAgo);
}