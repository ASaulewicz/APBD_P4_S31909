namespace APBD_MP4_S31909.DTOs;

public class PcDetailsDto : PcDto
{
    public List<PcComponentDto> Components { get; set; } = new();
}