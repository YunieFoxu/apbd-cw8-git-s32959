namespace apbd_cw8_git_s32959.DTOs;

public class GetPatientDto
{
    public string Pesel { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public int Age { get; set; }
    public string Sex { get; set; }
    public List<AdmissionDto> Admissions { get; set; }
    public List<BedAssignmentDto> BedAssignments { get; set; }
}