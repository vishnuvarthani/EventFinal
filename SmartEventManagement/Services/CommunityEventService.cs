using Microsoft.EntityFrameworkCore;
using SmartEventManagement.Data;
using SmartEventManagement.Models;
using SmartEventManagement.Models.ViewModels;

namespace SmartEventManagement.Services;

public class CommunityEventService : ICommunityEventService
{
    private readonly AppDbContext _db;

    public CommunityEventService(AppDbContext db)
    {
        _db = db;
    }

    public int MemberCount => _db.Members.Count(m => m.Role == "Member");
    public int BookingCount => _db.TicketBookings.Count();
    public int InquiryCount => _db.GuestInquiries.Count();

    public IReadOnlyList<CommunityEvent> GetUpcomingEvents() =>
        _db.Events
            .Include(e => e.SeatOptions)
            .Include(e => e.Reviews)
            .AsNoTracking()
            .OrderBy(e => e.EventDate)
            .ToList();

    public IReadOnlyList<CommunityEvent> GetAllEventsForAdmin() =>
        _db.Events
            .Include(e => e.SeatOptions)
            .Include(e => e.Reviews)
            .AsNoTracking()
            .OrderByDescending(e => e.EventDate)
            .ToList();

    public EventSearchViewModel SearchEvents(EventSearchViewModel search)
    {
        IEnumerable<CommunityEvent> results = GetUpcomingEvents();

        if (!string.IsNullOrWhiteSpace(search.Keyword))
        {
            results = results.Where(e => e.Name.Contains(search.Keyword, StringComparison.OrdinalIgnoreCase) ||
                                         e.Description.Contains(search.Keyword, StringComparison.OrdinalIgnoreCase));
        }

        if (search.Category.HasValue)
        {
            results = results.Where(e => e.Category == search.Category.Value);
        }

        if (search.Date.HasValue)
        {
            results = results.Where(e => e.EventDate.Date == search.Date.Value.Date);
        }

        if (!string.IsNullOrWhiteSpace(search.Location))
        {
            results = results.Where(e => e.Venue.Contains(search.Location, StringComparison.OrdinalIgnoreCase));
        }

        if (search.MaxPrice.HasValue)
        {
            results = results.Where(e => e.StartingPrice <= search.MaxPrice.Value);
        }

        search.Events = results.ToList();
        return search;
    }

    public CommunityEvent? GetEvent(int id) =>
        _db.Events
            .Include(e => e.SeatOptions)
            .Include(e => e.Reviews.OrderByDescending(r => r.SubmittedOn))
            .AsNoTracking()
            .FirstOrDefault(e => e.Id == id);

    public Member? ValidateMember(string email, string password, string? expectedRole = null)
    {
        var hashed = PasswordUtility.HashPassword(password);
        var query = _db.Members.AsNoTracking().Where(m =>
            m.Email.ToLower() == email.ToLower() &&
            m.PasswordHash == hashed);

        if (!string.IsNullOrWhiteSpace(expectedRole))
        {
            query = query.Where(m => m.Role == expectedRole);
        }

        return query.FirstOrDefault();
    }

    public Member? GetMember(int id) =>
        _db.Members.AsNoTracking().FirstOrDefault(m => m.Id == id);

    public IReadOnlyList<Member> GetAllMembers() =>
        _db.Members.AsNoTracking().OrderByDescending(m => m.RegisteredOn).ToList();

    public bool EmailExists(string email) =>
        _db.Members.Any(m => m.Email.ToLower() == email.ToLower());

    public Member RegisterMember(RegisterViewModel model)
    {
        var member = new Member
        {
            FullName = model.FullName,
            Email = model.Email,
            PasswordHash = PasswordUtility.HashPassword(model.Password),
            PhoneNumber = model.PhoneNumber,
            Role = "Member",
            Preferences = model.Preferences,
            RegisteredOn = DateTime.Now
        };

        _db.Members.Add(member);
        _db.SaveChanges();
        return member;
    }

    public TicketBooking? CreateBooking(int eventId, int memberId, SeatType seatType, int quantity, out string errorMessage)
    {
        errorMessage = string.Empty;
        var communityEvent = _db.Events
            .Include(e => e.SeatOptions)
            .FirstOrDefault(e => e.Id == eventId);

        if (communityEvent is null)
        {
            errorMessage = "The selected event could not be found.";
            return null;
        }

        var seat = communityEvent.SeatOptions.FirstOrDefault(s => s.SeatType == seatType);
        if (seat is null || seat.Remaining < quantity)
        {
            errorMessage = "That seat type does not have enough remaining tickets.";
            return null;
        }

        seat.Reserved += quantity;
        var booking = new TicketBooking
        {
            EventId = communityEvent.Id,
            MemberId = memberId,
            EventName = communityEvent.Name,
            SeatType = seatType,
            Quantity = quantity,
            UnitPrice = seat.Price,
            BookedOn = DateTime.Now
        };

        _db.TicketBookings.Add(booking);
        _db.SaveChanges();
        return booking;
    }

    public IReadOnlyList<TicketBooking> GetBookingsForMember(int memberId) =>
        _db.TicketBookings
            .AsNoTracking()
            .Where(b => b.MemberId == memberId)
            .OrderByDescending(b => b.BookedOn)
            .ToList();

    public bool CanReviewEvent(int eventId, int memberId)
    {
        var booked = _db.TicketBookings.Any(b => b.EventId == eventId && b.MemberId == memberId);
        var alreadyReviewed = _db.EventReviews.Any(r => r.EventId == eventId && r.MemberId == memberId);
        return booked && !alreadyReviewed;
    }

    public EventReview? SubmitReview(SubmitReviewViewModel model, int memberId, string memberName, out string errorMessage)
    {
        errorMessage = string.Empty;
        if (!_db.Events.Any(e => e.Id == model.EventId))
        {
            errorMessage = "The event could not be found.";
            return null;
        }

        if (!CanReviewEvent(model.EventId, memberId))
        {
            errorMessage = "Only members with a booking can submit one review per event.";
            return null;
        }

        var review = new EventReview
        {
            EventId = model.EventId,
            MemberId = memberId,
            MemberName = memberName,
            Rating = model.Rating,
            Comment = model.Comment,
            SubmittedOn = DateTime.Now
        };

        _db.EventReviews.Add(review);
        _db.SaveChanges();
        return review;
    }

    public IReadOnlyList<EventReview> GetReviewsForMember(int memberId) =>
        _db.EventReviews
            .AsNoTracking()
            .Where(r => r.MemberId == memberId)
            .OrderByDescending(r => r.SubmittedOn)
            .ToList();

    public void SubmitInquiry(GuestInquiryViewModel model)
    {
        _db.GuestInquiries.Add(new GuestInquiry
        {
            Name = model.Name,
            Email = model.Email,
            Subject = model.Subject,
            Message = model.Message,
            SubmittedOn = DateTime.Now
        });
        _db.SaveChanges();
    }

    public IReadOnlyList<GuestInquiry> GetAllInquiries() =>
        _db.GuestInquiries.AsNoTracking().OrderByDescending(i => i.SubmittedOn).ToList();

    public CommunityEvent CreateEvent(AdminEventViewModel model)
    {
        var communityEvent = new CommunityEvent
        {
            Name = model.Name,
            Category = model.Category,
            EventDate = model.EventDate,
            Venue = model.Venue,
            Organizer = model.Organizer,
            Description = model.Description,
            ImageUrl = model.ImageUrl,
            SeatOptions = BuildSeatOptions(model)
        };

        _db.Events.Add(communityEvent);
        _db.SaveChanges();
        return communityEvent;
    }

    public bool UpdateEvent(AdminEventViewModel model)
    {
        var existing = _db.Events
            .Include(e => e.SeatOptions)
            .FirstOrDefault(e => e.Id == model.Id);

        if (existing is null)
        {
            return false;
        }

        existing.Name = model.Name;
        existing.Category = model.Category;
        existing.EventDate = model.EventDate;
        existing.Venue = model.Venue;
        existing.Organizer = model.Organizer;
        existing.Description = model.Description;
        existing.ImageUrl = model.ImageUrl;

        _db.EventSeatOptions.RemoveRange(existing.SeatOptions);
        existing.SeatOptions = BuildSeatOptions(model);
        _db.SaveChanges();
        return true;
    }

    public bool DeleteEvent(int id)
    {
        var existing = _db.Events
            .Include(e => e.SeatOptions)
            .Include(e => e.Reviews)
            .Include(e => e.Bookings)
            .FirstOrDefault(e => e.Id == id);

        if (existing is null)
        {
            return false;
        }

        _db.TicketBookings.RemoveRange(existing.Bookings);
        _db.EventReviews.RemoveRange(existing.Reviews);
        _db.EventSeatOptions.RemoveRange(existing.SeatOptions);
        _db.Events.Remove(existing);
        _db.SaveChanges();
        return true;
    }

    public AdminEventViewModel? GetAdminEvent(int id)
    {
        var existing = _db.Events.Include(e => e.SeatOptions).AsNoTracking().FirstOrDefault(e => e.Id == id);
        if (existing is null)
        {
            return null;
        }

        var standard = existing.SeatOptions.FirstOrDefault(s => s.SeatType == SeatType.Standard);
        var premium = existing.SeatOptions.FirstOrDefault(s => s.SeatType == SeatType.Premium);
        var vip = existing.SeatOptions.FirstOrDefault(s => s.SeatType == SeatType.VIP);

        return new AdminEventViewModel
        {
            Id = existing.Id,
            Name = existing.Name,
            Category = existing.Category,
            EventDate = existing.EventDate,
            Venue = existing.Venue,
            Organizer = existing.Organizer,
            Description = existing.Description,
            ImageUrl = existing.ImageUrl,
            StandardPrice = standard?.Price ?? 0,
            StandardCapacity = standard?.Capacity ?? 0,
            PremiumPrice = premium?.Price ?? 0,
            PremiumCapacity = premium?.Capacity ?? 0,
            VipPrice = vip?.Price ?? 0,
            VipCapacity = vip?.Capacity ?? 0
        };
    }

    private static List<EventSeatOption> BuildSeatOptions(AdminEventViewModel model)
    {
        var seatOptions = new List<EventSeatOption>();

        if (model.StandardCapacity > 0)
        {
            seatOptions.Add(new EventSeatOption { SeatType = SeatType.Standard, Price = model.StandardPrice, Capacity = model.StandardCapacity });
        }

        if (model.PremiumCapacity > 0)
        {
            seatOptions.Add(new EventSeatOption { SeatType = SeatType.Premium, Price = model.PremiumPrice, Capacity = model.PremiumCapacity });
        }

        if (model.VipCapacity > 0)
        {
            seatOptions.Add(new EventSeatOption { SeatType = SeatType.VIP, Price = model.VipPrice, Capacity = model.VipCapacity });
        }

        return seatOptions;
    }
}
