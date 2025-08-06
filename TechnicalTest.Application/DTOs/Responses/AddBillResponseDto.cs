namespace TechnicalTest.Application.DTOs.Responses;

public class AddBillResponseDto
{
    public int Id { get; set; }
    public int ErrorState { get; set; }
    public string ErrorMessage { get; set; }
    public BillDetailsDto? CreatedBill { get; set; }
}