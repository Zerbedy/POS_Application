using PosApp.Core.Data;
using PosApp.Core.Models;
using PosApp.Core.Services;

namespace PosApp.Core.Tests;

public class StaffServiceTests : IDisposable
{
    private readonly TestDatabase _test = new();
    private readonly StaffService _staff;

    public StaffServiceTests() => _staff = new StaffService(_test.Db, TimeProvider.System);

    public void Dispose() => _test.Dispose();

    [Fact]
    public void SignIn_with_correct_pin_returns_staff_and_records_it()
    {
        var staff = _staff.SignIn(DemoData.BartenderPin);

        Assert.NotNull(staff);
        Assert.Equal("Sam", staff.Name);
        Assert.Contains(_test.Db.AuditEvents, a => a.Type == AuditType.SignIn && a.StaffId == staff.Id);
    }

    [Fact]
    public void SignIn_with_wrong_pin_returns_null()
    {
        Assert.Null(_staff.SignIn("0000"));
    }

    [Fact]
    public void SignIn_ignores_inactive_staff()
    {
        var sam = _test.Db.Staff.Single(s => s.Name == "Sam");
        sam.IsActive = false;
        _test.Db.SaveChanges();

        Assert.Null(_staff.SignIn(DemoData.BartenderPin));
    }
}
