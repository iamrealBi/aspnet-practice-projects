namespace DeviceDetectionApi.Models;

public class DeviceInfo
{
    public string UserAgent { get; set; } = string.Empty;
    public bool LaDienThoai { get; set; }
    public bool LaTablet { get; set; }
    public string LoaiThietBi { get; set; } = string.Empty;
    public string TrinhDuyet { get; set; } = string.Empty;
}
