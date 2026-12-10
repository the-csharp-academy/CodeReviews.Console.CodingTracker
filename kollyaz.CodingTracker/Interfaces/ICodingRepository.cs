using kollyaz.CodingTracker.Models;

namespace kollyaz.CodingTracker.Interfaces;

internal interface ICodingRepository
{
    void AddSession(CodingSession session);

    IReadOnlyList<CodingSession> GetAllSessions();

    IReadOnlyList<CodingSession> GetSessions(
        DateTime? startDate,
        DateTime? endDate,
        bool descending
    );
    void UpdateSession(CodingSession session);

    void DeleteSession(int id);
}