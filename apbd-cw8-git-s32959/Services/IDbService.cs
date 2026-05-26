using apbd_cw8_git_s32959.DTOs;

namespace apbd_cw8_git_s32959.Services;

public interface IDbService
{
    public Task<List<GetPatientDto>> GetAllPatients(String search);
    public Task AddBedAssignment(AddBedAssignmentDto dto, string patientPesel);
}