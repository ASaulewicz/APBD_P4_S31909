namespace APBD_MP4_S31909.Entities;

public class PCComponent
{
    public int PCId { get; set; }
    public PC PC { get; set; } = null!;
    
    public string ComponentCode { get; set; } = null!;
    public Component Component { get; set; } = null!;
    
    public int Amount { get; set; }
}