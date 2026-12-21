using Gym_MVC_Route_Project.Entities;
using Gym_MVC_Route_Project.Repositories.Interfaces;
using Gym_MVC_Route_Project.Services.Interfaces;
using Gym_MVC_Route_Project.ViewModels;

namespace Gym_MVC_Route_Project.Services.Implementation
{
    public class MemberService : IMemberService
    {
        private const string DefaultCountry = "Egypt";

        private readonly IMemberRepository _memberRepository;
        private readonly IMemberShipRepository _memberShipRepository;

        public MemberService(IMemberRepository memberRepository, IMemberShipRepository memberShipRepository)
        {
            _memberRepository = memberRepository;
            _memberShipRepository = memberShipRepository;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken cancellationToken = default)
        {
            var members = await _memberRepository.GetAllAsync(cancellationToken);

            return members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender
            }).ToList();
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken cancellationToken = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, cancellationToken);
            if (member is null)
            {
                return null;
            }

            var current = await _memberShipRepository.GetCurrentMemberShipAsync(id, cancellationToken);

            return new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender,
                DateOfBirth = member.DateOfBirth,
                Address = FormatAddress(member.Address),
                PlanName = current?.Plan.Name,
                MembershipStatus = current?.Status,
                MembershipStartDate = current?.StartDate,
                MembershipEndDate = current?.EndDate
            };
        }

        public async Task<ServiceResult> CreateMemberAsync(CreateMemberViewModel model, CancellationToken cancellationToken = default)
        {
            if (model.Gender is null)
            {
                return ServiceResult.Fail("Gender is required.", nameof(model.Gender));
            }

            var email = model.Email.Trim();
            var phone = model.Phone.Trim();

            if (await _memberRepository.AnyAsync(m => m.Email == email, cancellationToken))
            {
                return ServiceResult.Fail("This email is already registered.", nameof(model.Email));
            }

            if (await _memberRepository.AnyAsync(m => m.Phone == phone, cancellationToken))
            {
                return ServiceResult.Fail("This phone number is already registered.", nameof(model.Phone));
            }

            var member = new Member
            {
                Name = model.Name.Trim(),
                Email = email,
                Phone = phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender.Value,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street.Trim(),
                    City = model.City.Trim(),
                    Country = DefaultCountry
                }
            };

            return await _memberRepository.AddAsync(member, cancellationToken) > 0
                ? ServiceResult.Success()
                : ServiceResult.Fail("Member failed to save. Please try again.");
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken cancellationToken = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, cancellationToken);
            if (member is null)
            {
                return null;
            }

            return new UpdateMemberViewModel
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address.BuildingNumber,
                Street = member.Address.Street,
                City = member.Address.City
            };
        }

        public async Task<ServiceResult> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken cancellationToken = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, cancellationToken);
            if (member is null)
            {
                return ServiceResult.Fail("Member not found.");
            }

            var email = model.Email.Trim();
            var phone = model.Phone.Trim();

            if (await _memberRepository.AnyAsync(m => m.Email == email && m.Id != id, cancellationToken))
            {
                return ServiceResult.Fail("This email is already used by another member.", nameof(model.Email));
            }

            if (await _memberRepository.AnyAsync(m => m.Phone == phone && m.Id != id, cancellationToken))
            {
                return ServiceResult.Fail("This phone number is already used by another member.", nameof(model.Phone));
            }

            member.Email = email;
            member.Phone = phone;
            member.Address.BuildingNumber = model.BuildingNumber;
            member.Address.Street = model.Street.Trim();
            member.Address.City = model.City.Trim();
            member.UpdatedAt = DateTime.Now;

            return await _memberRepository.UpdateAsync(cancellationToken) > 0
                ? ServiceResult.Success()
                : ServiceResult.Fail("Member failed to update. Please try again.");
        }

        public async Task<MemberDeleteViewModel?> GetMemberToDeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, cancellationToken);
            if (member is null)
            {
                return null;
            }

            var current = await _memberShipRepository.GetCurrentMemberShipAsync(id, cancellationToken);

            return new MemberDeleteViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                PlanName = current?.Plan.Name,
                MembershipStatus = current?.Status
            };
        }

        public async Task<ServiceResult> DeleteMemberAsync(int id, CancellationToken cancellationToken = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, cancellationToken);
            if (member is null)
            {
                return ServiceResult.Fail("Member not found.");
            }

            var hasCurrentMemberShip = await _memberShipRepository.AnyAsync(
                ms => ms.MemberId == id && ms.EndDate > DateTime.Now,
                cancellationToken);

            if (hasCurrentMemberShip)
            {
                return ServiceResult.Fail("This member still has an active or upcoming membership. Cancel the membership first.");
            }

            return await _memberRepository.DeleteAsync(member, cancellationToken) > 0
                ? ServiceResult.Success()
                : ServiceResult.Fail("Member failed to delete. Please try again.");
        }

        private static string FormatAddress(Address address)
        {
            return $"{address.BuildingNumber} {address.Street}, {address.City}, {address.Country}";
        }
    }
}