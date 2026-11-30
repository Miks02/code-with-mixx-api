using CodeWithMixx.API.Domain.Entities.Assignments;
using CodeWithMixx.API.Domain.Entities.Inquiries;
using CodeWithMixx.API.Domain.Entities.Reservations;
using CodeWithMixx.API.Domain.Entities.Users;

namespace CodeWithMixx.API.Domain.Entities.Admins;

public class Admin
{
    public User User { get; private set; } = null!;
    public string UserId { get; private set; } = null!;

    private readonly List<Inquiry> _inquiries = [];
    public IReadOnlyCollection<Inquiry> Inquiries => _inquiries.AsReadOnly();

    private readonly List<Reservation> _reservations = [];
    public IReadOnlyCollection<Reservation> Reservations => _reservations.AsReadOnly();

    private readonly List<Assignment> _assignments = [];
    public IReadOnlyCollection<Assignment> Assignments => _assignments.AsReadOnly();

    private Admin() {}

    public static Admin Create(string userId)
    {
        return new Admin
        {
            UserId = userId
        };
    }
}