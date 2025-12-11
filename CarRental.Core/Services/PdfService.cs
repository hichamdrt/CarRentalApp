using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using CarRental.Core.Entities;

namespace CarRental.Core.Services;

public interface IPdfService
{
    byte[] GenerateContract(Booking booking);
}

public class PdfService : IPdfService
{
    public PdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GenerateContract(Booking booking)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header()
                    .Text("Car Rental Agreement")
                    .SemiBold().FontSize(24).FontColor(Colors.Blue.Medium);

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Column(x =>
                    {
                        x.Spacing(20);

                        x.Item().Text($"Contract Number: #{booking.Id}");
                        x.Item().Text($"Date: {DateTime.Now:d}");

                        x.Item().LineHorizontal(1);

                        x.Item().Text("Customer Details").Bold().FontSize(16);
                        x.Item().Text($"Name: {booking.User?.FirstName} {booking.User?.LastName}");
                        x.Item().Text($"Email: {booking.User?.Email}");

                        x.Item().LineHorizontal(1);

                        x.Item().Text("Vehicle Details").Bold().FontSize(16);
                        x.Item().Text($"Car: {booking.Vehicle?.Brand} {booking.Vehicle?.Model}");
                        x.Item().Text($"License Plate: {booking.Vehicle?.LicensePlate}");
                        x.Item().Text($"Daily Rate: {booking.Vehicle?.DailyRate:C}");

                        x.Item().LineHorizontal(1);

                        x.Item().Text("Rental Period").Bold().FontSize(16);
                        x.Item().Text($"From: {booking.StartDate:d}");
                        x.Item().Text($"To: {booking.EndDate:d}");
                        x.Item().Text($"Total Days: {(booking.EndDate - booking.StartDate).Days}");
                        
                        x.Item().Text($"Total Price: {booking.TotalPrice:C}").Bold().FontSize(18).FontColor(Colors.Green.Medium);

                        x.Item().PaddingTop(50).Text("Signatures:").Bold();
                        x.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Lessor");
                                c.Item().PaddingTop(30).LineHorizontal(1);
                            });
                            row.ConstantItem(50);
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Lessee");
                                c.Item().PaddingTop(30).LineHorizontal(1);
                            });
                        });
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                    });
            });
        })
        .GeneratePdf();
    }
}
