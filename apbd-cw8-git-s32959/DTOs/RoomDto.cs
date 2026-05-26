namespace apbd_cw8_git_s32959.DTOs;

public class RoomDto
{
    public string Id { get; set; } = null!;
    public int WardId { get; set; }
    public bool HasTv { get; set; }
    public WardDto Ward { get; set; }
}