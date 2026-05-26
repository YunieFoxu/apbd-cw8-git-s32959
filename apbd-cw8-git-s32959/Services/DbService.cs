using apbd_cw8_git_s32959.Data;
using apbd_cw8_git_s32959.DTOs;
using apbd_cw8_git_s32959.Exceptions;
using apbd_cw8_git_s32959.Models;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw8_git_s32959.Services;

public class DbService : IDbService
{
    private readonly Apbd8Context _context;

    public DbService(Apbd8Context context)
    {
        _context = context;
    }

    public async Task<List<GetPatientDto>> GetAllPatients(String search)
    {
        IQueryable<Patient> patients = _context.Patients;
        if (!string.IsNullOrEmpty(search))
        {
            patients = _context.Patients.Where(p => p.FirstName.Contains(search) || p.LastName.Contains(search));
        }
        
        var result = await patients
            .Select(p => new GetPatientDto()
            {
                Pesel = p.Pesel,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Age = p.Age,
                Sex = p.Sex ? "Male" : "Female",
                Admissions = _context.Admissions
                    .Where(a => a.PatientPesel==p.Pesel)
                    .Select(a => new AdmissionDto()
                {
                    Id = a.Id,
                    AdmissionDate = a.AdmissionDate,
                    DischargeDate = a.DischargeDate,
                    Ward = _context.Wards.Where(w => w.Id==a.WardId).Select(w => new WardDto()
                    {
                        Id = w.Id,
                        Name = w.Name,
                        Description = w.Description
                    }).First()
                }).ToList(),
                BedAssignments = _context.BedAssignments
                    .Where(ba => ba.PatientPesel==p.Pesel)
                    .Select(ba => new BedAssignmentDto()
                {
                    Id = ba.Id,
                    From = ba.From,
                    To = ba.To,
                    Bed = _context.Beds.Where(b => b.Id==ba.BedId).Select(b => new BedDto()
                    {
                        Id = b.Id,
                        BedType = _context.BedTypes.Where(bt => bt.Id==b.BedTypeId).Select(bt => new BedTypeDto()
                        {
                            Id = bt.Id,
                            Name = bt.Name,
                            Description = bt.Description
                        }).First(),
                        Room = _context.Rooms.Where(r => r.Id==b.RoomId).Select(r => new RoomDto()
                        {
                        Id = r.Id,
                        HasTv = r.HasTv,
                        Ward = _context.Wards.Select(w => new WardDto()
                        {
                            Id = w.Id,
                            Name = w.Name,
                            Description = w.Description
                        }).First()
                    }).First()
                    }).First(),
                }).ToList()
            }).ToListAsync();
        return result;
    }

    public async Task AddBedAssignment(AddBedAssignmentDto dto, string patientPesel)
    {
        var to = (dto.To == null) ? DateTime.Today : dto.To;
        var beds = _context.Beds.Where(b => b.BedType.Name == dto.BedType)
            .Where(b => b.Room.Ward.Name == dto.Ward)
            .Where(b => _context.BedAssignments
                .Where(ba=>ba.BedId==b.Id)
                .Where(ba => !((ba.From<dto.From && (ba.To==null ? DateTime.Today : ba.To) <dto.From) 
                               || 
                               (ba.From>to && (ba.To==null ? DateTime.Today : ba.To)>to)))
                .Count() == 0)
            .ToList();
        if (beds.Count==0) throw new NoBedsAvailableException();

        await _context.BedAssignments.AddAsync(new BedAssignment()
        {
            PatientPesel = patientPesel,
            BedId = beds.First().Id,
            From = dto.From,
            To = dto.To
        });
        await _context.SaveChangesAsync();
    }
}