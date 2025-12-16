using CadastralWeb.Domain.Data;
using CadastralWeb.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CadastralWeb.App.Data
{
    public static class DbInitializer
    {
        public static void Initialize(CadastralDbContext context)
        {
            context.Database.Migrate(); // Гарантируем, что миграции применены

            // 1. Регионы
            if (!context.Regions.Any())
            {
                var regions = new Region[]
                {
                    new Region { Name = "Брянский район", Code = "32-01" },
                    new Region { Name = "Дятьковский район", Code = "32-02" },
                    new Region { Name = "Жуковский район", Code = "32-03" },
                    new Region { Name = "Карачевский район", Code = "32-04" },
                    new Region { Name = "Клетнянский район", Code = "32-05" },
                    new Region { Name = "Навлинский район", Code = "32-06" },
                    new Region { Name = "Почепский район", Code = "32-07" },
                    new Region { Name = "Севский район", Code = "32-08" },
                    new Region { Name = "Стародубский район", Code = "32-09" },
                    new Region { Name = "Суражский район", Code = "32-10" },
                    new Region { Name = "Трубчевский район", Code = "32-11" },
                    new Region { Name = "Унечский район", Code = "32-12" },
                    new Region { Name = "Выгоничский район", Code = "32-13" },
                    new Region { Name = "Гордеевский район", Code = "32-14" }
                };
                context.Regions.AddRange(regions);
                context.SaveChanges();
            }

            // 2. Типы недвижимости
            if (!context.RealEstateTypes.Any())
            {
                var types = new RealEstateType[]
                {
                    new RealEstateType { Name = "Земельный участок (ИЖС)" },
                    new RealEstateType { Name = "Земельный участок (ЛПХ)" },
                    new RealEstateType { Name = "Земельный участок (СХН)" },
                    new RealEstateType { Name = "Жилой дом" },
                    new RealEstateType { Name = "Квартира" },
                    new RealEstateType { Name = "Комната" },
                    new RealEstateType { Name = "Гараж" },
                    new RealEstateType { Name = "Машино-место" },
                    new RealEstateType { Name = "Нежилое здание" },
                    new RealEstateType { Name = "Торговое помещение" },
                    new RealEstateType { Name = "Складское помещение" },
                    new RealEstateType { Name = "Объект незавершенного строительства" }
                };
                context.RealEstateTypes.AddRange(types);
                context.SaveChanges();
            }

            // 3. Типы документов
            if (!context.DocumentTypes.Any())
            {
                var docTypes = new DocumentType[]
                {
                    new DocumentType { Name = "Выписка из ЕГРН" },
                    new DocumentType { Name = "Свидетельство о праве собственности" },
                    new DocumentType { Name = "Договор купли-продажи" },
                    new DocumentType { Name = "Договор дарения" },
                    new DocumentType { Name = "Свидетельство о праве на наследство" },
                    new DocumentType { Name = "Технический паспорт" },
                    new DocumentType { Name = "Межевой план" },
                    new DocumentType { Name = "Акт ввода в эксплуатацию" },
                    new DocumentType { Name = "Постановление администрации" }
                };
                context.DocumentTypes.AddRange(docTypes);
                context.SaveChanges();
            }

            // 4. Параметры оценки
            if (!context.ValuationParameters.Any())
            {
                var valuationParams = new ValuationParameter[]
                {
                    new ValuationParameter { Name = "Материал стен", DataType = "String" },
                    new ValuationParameter { Name = "Год постройки", DataType = "Number" },
                    new ValuationParameter { Name = "Наличие газа", DataType = "String" },
                    new ValuationParameter { Name = "Наличие водопровода", DataType = "String" },
                    new ValuationParameter { Name = "Удаленность от центра (км)", DataType = "Number" },
                    new ValuationParameter { Name = "Категория земель", DataType = "String" },
                    new ValuationParameter { Name = "Дата последнего капремонта", DataType = "Date" }
                };
                context.ValuationParameters.AddRange(valuationParams);
                context.SaveChanges();
            }

            // 5. Объекты недвижимости (Проверяем и добавляем, только если их нет)
            if (!context.RealEstateObjects.Any())
            {
                // Получаем ID справочников (они уже точно есть благодаря коду выше)
                var r = context.Regions.ToDictionary(x => x.Name, x => x.Id);
                var t = context.RealEstateTypes.ToDictionary(x => x.Name, x => x.Id);

                var objects = new RealEstateObject[]
                {
                   // Брянский район
                    new RealEstateObject { CadastralNumber = "32:02:0170101:123", Address = "Брянская обл., Брянский р-н, с. Супонево, ул. Фрунзе, д. 15", RegionId = r["Брянский район"], TypeId = t["Жилой дом"], TotalArea = 120.5m, ConstructionYear = 2015, PhysicalWear = 5, Latitude = 53.2154, Longitude = 34.3210 },
                    new RealEstateObject { CadastralNumber = "32:02:0170102:45", Address = "Брянская обл., Брянский р-н, с. Супонево, ул. Ленина, д. 40", RegionId = r["Брянский район"], TypeId = t["Земельный участок (ИЖС)"], TotalArea = 1500m, ConstructionYear = null, PhysicalWear = null, Latitude = 53.2180, Longitude = 34.3250 },
                    new RealEstateObject { CadastralNumber = "32:02:0250201:88", Address = "Брянская обл., Брянский р-н, п. Путевка, ул. Рославльская, д. 10", RegionId = r["Брянский район"], TypeId = t["Торговое помещение"], TotalArea = 350.0m, ConstructionYear = 2010, PhysicalWear = 15, Latitude = 53.2510, Longitude = 34.3010 },
                    
                    // Дятьковский район
                    new RealEstateObject { CadastralNumber = "32:04:0010101:56", Address = "Брянская обл., г. Дятьково, ул. Ленина, д. 180", RegionId = r["Дятьковский район"], TypeId = t["Квартира"], TotalArea = 45.2m, ConstructionYear = 1985, PhysicalWear = 35, Latitude = 53.5950, Longitude = 34.3450 },
                    new RealEstateObject { CadastralNumber = "32:04:0010105:12", Address = "Брянская обл., г. Дятьково, ул. Карла Маркса, д. 5", RegionId = r["Дятьковский район"], TypeId = t["Нежилое здание"], TotalArea = 210.0m, ConstructionYear = 1960, PhysicalWear = 60, Latitude = 53.5910, Longitude = 34.3380 },
                    new RealEstateObject { CadastralNumber = "32:04:0210301:99", Address = "Брянская обл., Дятьковский р-н, п. Ивот, ул. Дзержинского, д. 12", RegionId = r["Дятьковский район"], TypeId = t["Жилой дом"], TotalArea = 85.0m, ConstructionYear = 1990, PhysicalWear = 30, Latitude = 53.6820, Longitude = 34.1950 },

                    // Жуковский район
                    new RealEstateObject { CadastralNumber = "32:08:0010201:201", Address = "Брянская обл., г. Жуковка, ул. Калинина, д. 25", RegionId = r["Жуковский район"], TypeId = t["Жилой дом"], TotalArea = 95.5m, ConstructionYear = 2005, PhysicalWear = 20, Latitude = 53.5320, Longitude = 33.7280 },
                    new RealEstateObject { CadastralNumber = "32:08:0010405:33", Address = "Брянская обл., г. Жуковка, пер. Почтовый, д. 4", RegionId = r["Жуковский район"], TypeId = t["Гараж"], TotalArea = 24.0m, ConstructionYear = 1995, PhysicalWear = 25, Latitude = 53.5350, Longitude = 33.7250 },
                    
                    // Карачевский район
                    new RealEstateObject { CadastralNumber = "32:10:0010101:777", Address = "Брянская обл., г. Карачев, ул. Советская, д. 60", RegionId = r["Карачевский район"], TypeId = t["Квартира"], TotalArea = 62.0m, ConstructionYear = 1975, PhysicalWear = 45, Latitude = 53.1250, Longitude = 34.9850 },
                    new RealEstateObject { CadastralNumber = "32:10:0010102:11", Address = "Брянская обл., г. Карачев, ул. 50 лет Октября, д. 2", RegionId = r["Карачевский район"], TypeId = t["Торговое помещение"], TotalArea = 115.0m, ConstructionYear = 2000, PhysicalWear = 20, Latitude = 53.1210, Longitude = 34.9810 },

                    // Клетнянский район
                    new RealEstateObject { CadastralNumber = "32:11:0010101:5", Address = "Брянская обл., п. Клетня, ул. Лесная, д. 30", RegionId = r["Клетнянский район"], TypeId = t["Земельный участок (ЛПХ)"], TotalArea = 2500m, ConstructionYear = null, PhysicalWear = null, Latitude = 53.3850, Longitude = 33.2150 },
                    new RealEstateObject { CadastralNumber = "32:11:0010102:9", Address = "Брянская обл., п. Клетня, ул. Пятницкая, д. 10", RegionId = r["Клетнянский район"], TypeId = t["Жилой дом"], TotalArea = 70.0m, ConstructionYear = 1980, PhysicalWear = 40, Latitude = 53.3880, Longitude = 33.2180 },

                    // Навлинский район
                    new RealEstateObject { CadastralNumber = "32:17:0010501:44", Address = "Брянская обл., п. Навля, ул. Розы Люксембург, д. 15", RegionId = r["Навлинский район"], TypeId = t["Жилой дом"], TotalArea = 110.0m, ConstructionYear = 2012, PhysicalWear = 10, Latitude = 52.8250, Longitude = 34.4950 },
                    new RealEstateObject { CadastralNumber = "32:17:0010502:22", Address = "Брянская обл., п. Навля, ул. Красных Партизан, д. 50", RegionId = r["Навлинский район"], TypeId = t["Земельный участок (ИЖС)"], TotalArea = 1200m, ConstructionYear = null, PhysicalWear = null, Latitude = 52.8280, Longitude = 34.4980 },

                    new RealEstateObject { CadastralNumber = "32:20:0010101:100", Address = "Брянская обл., г. Почеп, ул. Октябрьская, д. 10", RegionId = r["Почепский район"], TypeId = t["Нежилое здание"], TotalArea = 450.0m, ConstructionYear = 1955, PhysicalWear = 65, Latitude = 52.9280, Longitude = 33.4450 },
                    new RealEstateObject { CadastralNumber = "32:20:0250101:33", Address = "Брянская обл., Почепский р-н, с. Витовка, ул. Центральная, д. 5", RegionId = r["Почепский район"], TypeId = t["Земельный участок (СХН)"], TotalArea = 50000m, ConstructionYear = null, PhysicalWear = null, Latitude = 52.9500, Longitude = 33.4000 },

                    new RealEstateObject { CadastralNumber = "32:22:0010101:8", Address = "Брянская обл., г. Севск, ул. Ленина, д. 25", RegionId = r["Севский район"], TypeId = t["Жилой дом"], TotalArea = 88.0m, ConstructionYear = 1970, PhysicalWear = 50, Latitude = 52.1550, Longitude = 34.4900 },

                    new RealEstateObject { CadastralNumber = "32:23:0010202:55", Address = "Брянская обл., г. Стародуб, пл. Советская, д. 2", RegionId = r["Стародубский район"], TypeId = t["Нежилое здание"], TotalArea = 800.0m, ConstructionYear = 1985, PhysicalWear = 35, Latitude = 52.5850, Longitude = 32.7650 },
                    new RealEstateObject { CadastralNumber = "32:23:0010301:17", Address = "Брянская обл., г. Стародуб, ул. Свердлова, д. 45", RegionId = r["Стародубский район"], TypeId = t["Жилой дом"], TotalArea = 105.0m, ConstructionYear = 2008, PhysicalWear = 18, Latitude = 52.5820, Longitude = 32.7610 },

                    // Суражский район
                    new RealEstateObject { CadastralNumber = "32:25:0010101:42", Address = "Брянская обл., г. Сураж, ул. Ворошилова, д. 12", RegionId = r["Суражский район"], TypeId = t["Квартира"], TotalArea = 54.0m, ConstructionYear = 1982, PhysicalWear = 38, Latitude = 53.0150, Longitude = 32.3950 },

                    // Трубчевский район
                    new RealEstateObject { CadastralNumber = "32:26:0010201:7", Address = "Брянская обл., г. Трубчевск, ул. Брянская, д. 60", RegionId = r["Трубчевский район"], TypeId = t["Жилой дом"], TotalArea = 75.0m, ConstructionYear = 1965, PhysicalWear = 55, Latitude = 52.5810, Longitude = 33.7650 },
                    new RealEstateObject { CadastralNumber = "32:26:0010203:9", Address = "Брянская обл., г. Трубчевск, ул. Ленина, д. 80", RegionId = r["Трубчевский район"], TypeId = t["Машино-место"], TotalArea = 18.0m, ConstructionYear = 2018, PhysicalWear = 5, Latitude = 52.5780, Longitude = 33.7610 },

                    // Унечский район
                    new RealEstateObject { CadastralNumber = "32:27:0010501:66", Address = "Брянская обл., г. Унеча, ул. Октябрьская, д. 22", RegionId = r["Унечский район"], TypeId = t["Торговое помещение"], TotalArea = 160.0m, ConstructionYear = 2003, PhysicalWear = 22, Latitude = 52.8450, Longitude = 32.6750 },
                    new RealEstateObject { CadastralNumber = "32:27:0010504:11", Address = "Брянская обл., г. Унеча, ул. Иванова, д. 5", RegionId = r["Унечский район"], TypeId = t["Земельный участок (ИЖС)"], TotalArea = 1000m, ConstructionYear = null, PhysicalWear = null, Latitude = 52.8480, Longitude = 32.6780 },

                    // Выгоничский район
                    new RealEstateObject { CadastralNumber = "32:03:0010101:90", Address = "Брянская обл., п. Выгоничи, ул. Ленина, д. 33", RegionId = r["Выгоничский район"], TypeId = t["Жилой дом"], TotalArea = 92.0m, ConstructionYear = 1998, PhysicalWear = 28, Latitude = 53.0850, Longitude = 34.0550 },
                    new RealEstateObject { CadastralNumber = "32:03:0210201:15", Address = "Брянская обл., Выгоничский р-н, с. Кокино, ул. Советская, д. 1", RegionId = r["Выгоничский район"], TypeId = t["Объект незавершенного строительства"], TotalArea = 500.0m, ConstructionYear = 2020, PhysicalWear = 0, Latitude = 53.0650, Longitude = 34.0250 },

                    // Гордеевский район
                    new RealEstateObject { CadastralNumber = "32:05:0010101:2", Address = "Брянская обл., с. Гордеевка, ул. Кирова, д. 15", RegionId = r["Гордеевский район"], TypeId = t["Жилой дом"], TotalArea = 65.0m, ConstructionYear = 1975, PhysicalWear = 48, Latitude = 52.8750, Longitude = 31.9250 },
                    new RealEstateObject { CadastralNumber = "32:05:0010103:8", Address = "Брянская обл., с. Гордеевка, ул. Победы, д. 7", RegionId = r["Гордеевский район"], TypeId = t["Земельный участок (ЛПХ)"], TotalArea = 3000m, ConstructionYear = null, PhysicalWear = null, Latitude = 52.8780, Longitude = 31.9280 }
                };
                context.RealEstateObjects.AddRange(objects);
                context.SaveChanges();
            }

            if (!context.Documents.Any())
            {
                var objects = context.RealEstateObjects.ToList();
                var docTypes = context.DocumentTypes.ToList();
                var random = new Random();
                int docCounter = 1000;

                var documents = new List<Document>();

                foreach (var obj in objects)
                {
                    // Обязательно Выписка из ЕГРН
                    var egrnType = docTypes.FirstOrDefault(d => d.Name.Contains("ЕГРН")) ?? docTypes.First();
                    documents.Add(new Document
                    {
                        ObjectId = obj.Id,
                        TypeId = egrnType.Id,
                        DocumentNumber = $"ЕГРН-{docCounter++}",
                        IssueDate = DateTime.Now.AddMonths(-random.Next(1, 24))
                    });

                    if (random.Next(0, 2) == 1)
                    {
                        var randomType = docTypes[random.Next(0, docTypes.Count)];
                        documents.Add(new Document
                        {
                            ObjectId = obj.Id,
                            TypeId = randomType.Id,
                            DocumentNumber = $"ДОК-{docCounter++}",
                            IssueDate = DateTime.Now.AddYears(-random.Next(1, 10))
                        });
                    }
                }
                context.Documents.AddRange(documents);
                context.SaveChanges();
            }

            // Оценки
            if (!context.Valuations.Any())
            {
                var objects = context.RealEstateObjects.Include(o => o.RealEstateType).ToList();
                var valuations = new List<Valuation>();
                var random = new Random();

                foreach (var obj in objects)
                {
                    // Текущая оценка
                    decimal baseValue = obj.TotalArea * 35000; // Условная стоимость за метр
                    if (obj.RealEstateType.Name.Contains("Земельный")) baseValue = obj.TotalArea * 800;

                    valuations.Add(new Valuation
                    {
                        ObjectId = obj.Id,
                        ValuationDate = DateTime.Now.AddMonths(-1),
                        CadastralValue = baseValue,
                        ValuationMethod = "Сравнительный подход"
                    });

                    // Историческая оценка
                    if (random.Next(0, 2) == 1)
                    {
                        valuations.Add(new Valuation
                        {
                            ObjectId = obj.Id,
                            ValuationDate = DateTime.Now.AddYears(-3),
                            CadastralValue = baseValue * 0.85m,
                            ValuationMethod = "Затратный подход"
                        });
                    }
                }
                context.Valuations.AddRange(valuations);
                context.SaveChanges();
            }
        }
    }
}