namespace YapayZekaCVAnalizi.Application.DTOs.Requests;

public sealed record UpdateCvInfoRequest(
    string FullName,
    string Email,
    string PhoneNumber,
    string Summary);
