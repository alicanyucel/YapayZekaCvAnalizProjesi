namespace YapayZekaCVAnalizi.Application.DTOs.Requests;

public sealed record CreateCvInfoRequest(
    string FullName,
    string Email,
    string PhoneNumber,
    string Summary);
