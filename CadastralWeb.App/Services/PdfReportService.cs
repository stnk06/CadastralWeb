using CadastralWeb.App.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CadastralWeb.App.Services
{
    public class PdfReportService
    {
        public byte[] GenerateReport(ReportViewModel model)
        {
            // Настройка лицензии (Community - бесплатная для open-source и малого бизнеса)
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial")); // Используем стандартный шрифт

                    page.Header()
                        .Text("Аналитический отчет по кадастровой стоимости")
                        .SemiBold().FontSize(20).FontColor(Colors.Green.Darken2);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Item().Text($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

                            if (model.DateFrom.HasValue || model.DateTo.HasValue)
                            {
                                x.Item().Text($"Период: {model.DateFrom:dd.MM.yyyy} - {model.DateTo:dd.MM.yyyy}").FontSize(12);
                            }

                            x.Item().PaddingTop(10).Table(table =>
                            {
                                // Определение колонок
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3); // Регион
                                    columns.RelativeColumn();  // Кол-во
                                    columns.RelativeColumn(2); // Общая стоимость
                                    columns.RelativeColumn(2); // Средняя
                                });

                                // Заголовок таблицы
                                table.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Text("Регион");
                                    header.Cell().Element(CellStyle).Text("Кол-во");
                                    header.Cell().Element(CellStyle).Text("Общая стоимость");
                                    header.Cell().Element(CellStyle).Text("Средняя стоимость");

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                                    }
                                });

                                // Данные
                                foreach (var item in model.Items)
                                {
                                    table.Cell().Element(CellStyle).Text(item.GroupName);
                                    table.Cell().Element(CellStyle).Text(item.ObjectCount.ToString());
                                    table.Cell().Element(CellStyle).Text($"{item.TotalCadastralValue:N2} ₽");
                                    table.Cell().Element(CellStyle).Text($"{item.AverageCadastralValue:N2} ₽");

                                    static IContainer CellStyle(IContainer container)
                                    {
                                        return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
                                    }
                                }

                                // Итого
                                table.Footer(footer =>
                                {
                                    footer.Cell().Element(FooterStyle).Text("ИТОГО:");
                                    footer.Cell().Element(FooterStyle).Text(model.Items.Sum(x => x.ObjectCount).ToString());
                                    footer.Cell().Element(FooterStyle).Text($"{model.Items.Sum(x => x.TotalCadastralValue):N2} ₽");
                                    footer.Cell().Element(FooterStyle).Text("-");

                                    static IContainer FooterStyle(IContainer container)
                                    {
                                        return container.DefaultTextStyle(x => x.SemiBold()).PaddingTop(10);
                                    }
                                });
                            });
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Страница ");
                            x.CurrentPageNumber();
                        });
                });
            });

            return document.GeneratePdf();
        }
    }
}