using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecallPlatform.Models;

namespace RecallPlatform.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Employee", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Demo accounts for development and marking only.
        await EnsureUserAsync(services, "employee@andtr.test", "Employee", "Employee123!");
        await EnsureUserAsync(services, "customer@andtr.test", "Customer", "Customer123!");

        if (!await db.RecallNotices.AnyAsync())
        {
            db.RecallNotices.AddRange(SampleNotices());
            await db.SaveChangesAsync();
        }
    }

    private static async Task EnsureUserAsync(IServiceProvider services, string email, string role, string password)
    {
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException("Could not create seed user: " +
                    string.Join("; ", result.Errors.Select(e => e.Description)));
        }
        if (!await userManager.IsInRoleAsync(user, role))
            await userManager.AddToRoleAsync(user, role);
    }

    private static RecallNotice N(string number, string product, string reason, string firm,
        string classification, string status, DateTime date, string code) => new()
    {
        RecallNumber = number,
        ProductDescription = product,
        ReasonForRecall = reason,
        RecallingFirm = firm,
        Classification = classification,
        Status = status,
        DateInitiated = date,
        ProductCode = code
    };

    // SAMPLE DATA ONLY - fictional notices used until the real dataset is imported.
    private static List<RecallNotice> SampleNotices() => new()
    {
        N("SAMPLE-001", "Volumetric infusion pump, model IP-200", "Software fault can cause under-delivery of medication during long infusions", "Example Devices Ltd", "Class I", "Ongoing", new DateTime(2025, 1, 14), "FRN"),
        N("SAMPLE-002", "Hospital ventilator, model VX-5", "Oxygen sensor may give incorrect readings, risk of hypoxia", "Example Respiratory Ltd", "Class I", "Ongoing", new DateTime(2025, 2, 3), "CBK"),
        N("SAMPLE-003", "Implantable pacemaker programmer, model PP-9", "Programmer may fail to save settings, risk of incorrect pacing", "Example Cardio Systems", "Class II", "Ongoing", new DateTime(2025, 3, 21), "KRG"),
        N("SAMPLE-004", "Blood glucose meter, model GM-30", "Meter may display results in wrong units", "Example Diagnostics Ltd", "Class II", "Terminated", new DateTime(2024, 11, 5), "NBW"),
        N("SAMPLE-005", "Surgical stapler, 60mm reload cartridge", "Staples may not form correctly, risk of leakage at the surgical site", "Example Surgical Inc", "Class II", "Completed", new DateTime(2024, 9, 18), "GAG"),
        N("SAMPLE-006", "Total hip implant, size 4 femoral stem", "Higher than expected rate of early implant loosening", "Example Orthopaedics Ltd", "Class II", "Ongoing", new DateTime(2025, 4, 2), "LPH"),
        N("SAMPLE-007", "Insulin pen injector, model IP-7", "Dose dial may stick, risk of incorrect insulin dose", "Example Pharma Devices", "Class I", "Ongoing", new DateTime(2025, 5, 12), "KZH"),
        N("SAMPLE-008", "Automated external defibrillator, model AD-3", "Battery may drain faster than labelled and fail to deliver a shock", "Example Cardio Systems", "Class I", "Ongoing", new DateTime(2025, 6, 9), "MKJ"),
        N("SAMPLE-009", "Central venous catheter kit", "Packaging seal may be incomplete, risk of loss of sterility", "Example Devices Ltd", "Class III", "Completed", new DateTime(2024, 7, 30), "FOZ"),
        N("SAMPLE-010", "MRI head coil, model HC-12", "Coil may overheat during long scans, risk of patient burns", "Example Imaging Ltd", "Class II", "Ongoing", new DateTime(2025, 7, 22), "MOS"),
        N("SAMPLE-011", "Disposable syringe 10ml", "Plunger may separate from barrel during use", "Example Medical Supplies", "Class III", "Terminated", new DateTime(2024, 5, 6), "FMF"),
        N("SAMPLE-012", "Haemodialysis machine, model HD-8", "Software error may stop the blood pump without an alarm", "Example Renal Ltd", "Class I", "Ongoing", new DateTime(2025, 8, 11), "FKP"),
    };
}
