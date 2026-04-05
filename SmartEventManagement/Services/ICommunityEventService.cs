using SmartEventManagement.Models;
using SmartEventManagement.Models.ViewModels;

namespace SmartEventManagement.Services;

public interface ICommunityEventService
{
    IReadOnlyList<CommunityEvent> GetUpcomingEvents();
    EventSearchViewModel SearchEvents(EventSearchViewModel search);
    CommunityEvent? GetEvent(int id);
    Member? ValidateMember(string email, string password, string? expectedRole = null);
    Member? GetMember(int id);
    IReadOnlyList<Member> GetAllMembers();
    bool EmailExists(string email);
    Member RegisterMember(RegisterViewModel model);
    TicketBooking? CreateBooking(int eventId, int memberId, SeatType seatType, int quantity, out string errorMessage);
    IReadOnlyList<TicketBooking> GetBookingsForMember(int memberId);
    bool CanReviewEvent(int eventId, int memberId);
    EventReview? SubmitReview(SubmitReviewViewModel model, int memberId, string memberName, out string errorMessage);
    IReadOnlyList<EventReview> GetReviewsForMember(int memberId);
    void SubmitInquiry(GuestInquiryViewModel model);
    IReadOnlyList<GuestInquiry> GetAllInquiries();
    IReadOnlyList<CommunityEvent> GetAllEventsForAdmin();
    CommunityEvent CreateEvent(AdminEventViewModel model);
    bool UpdateEvent(AdminEventViewModel model);
    bool DeleteEvent(int id);
    AdminEventViewModel? GetAdminEvent(int id);
    int MemberCount { get; }
    int BookingCount { get; }
    int InquiryCount { get; }
}
