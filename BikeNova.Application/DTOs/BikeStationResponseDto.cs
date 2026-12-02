namespace BikeNova.Application.DTOs;

public class BikeStationResponseDto
{
    public int Id { get; set; }
    public string Location { get; set; } = string.Empty;
    public List<BikeResponseDto> Bikes { get; set; } = new();
    public int Capacity { get; set; }
    public int Vacancies { get; set; }
}