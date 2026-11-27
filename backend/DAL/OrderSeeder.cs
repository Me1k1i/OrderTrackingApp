using Microsoft.EntityFrameworkCore;
using OrderTracking.Models;

namespace OrderTracking.DAL;

public static class OrderSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        await dbContext.Database.ExecuteSqlRawAsync("""LOCK TABLE "Orders" IN SHARE ROW EXCLUSIVE MODE""");
        var claimed = await dbContext.Database.ExecuteSqlRawAsync(
            "INSERT INTO order_seed VALUES (true) ON CONFLICT DO NOTHING");
        if (claimed == 0 || await dbContext.Orders.AnyAsync())
        {
            await transaction.CommitAsync();
            return;
        }

        var today = DateTime.UtcNow.Date;
        Order Sample(string number, string description, OrderStatus status, int daysAgo, int hour, int elapsedHours = 0)
        {
            var createdAt = today.AddDays(-daysAgo).AddHours(hour);
            return Order.FromHistory(number, description, status, createdAt, createdAt.AddHours(elapsedHours));
        }

        dbContext.Orders.AddRange(
            Sample("ЗК-4101", "Бумага А4 и картриджи для бухгалтерии", OrderStatus.Delivered, 26, 9, 54),
            Sample("ЗК-4102", "Набор торцевых ключей для мастерской", OrderStatus.Delivered, 24, 14, 71),
            Sample("ЗК-4103", "Керамическая плитка для ванной комнаты", OrderStatus.Cancelled, 22, 11, 4),
            Sample("ЗК-4104", "Три рулона ткани для пошива штор", OrderStatus.Delivered, 19, 16, 49),
            Sample("ЗК-4105", "Комплект велосипедных покрышек", OrderStatus.Delivered, 18, 10, 77),
            Sample("ЗК-4106", "Стеллаж для хранения архивных папок", OrderStatus.Cancelled, 16, 12, 22),
            Sample("ЗК-4107", "Настольные лампы для читального зала", OrderStatus.Delivered, 15, 15, 51),
            Sample("ЗК-4108", "Фильтры для системы очистки воды", OrderStatus.Delivered, 13, 8, 36),
            Sample("ЗК-4109", "Коробки и упаковочная бумага для переезда", OrderStatus.Cancelled, 11, 13, 3),
            Sample("ЗК-4110", "Складной стол и четыре стула", OrderStatus.Shipped, 10, 17, 68),
            Sample("ЗК-4111", "Кофейные зёрна для кофейни", OrderStatus.Delivered, 9, 9, 29),
            Sample("ЗК-4112", "Комплект полок для теплицы", OrderStatus.Shipped, 8, 11, 58),
            Sample("ЗК-4113", "Чугунная сковорода и крышка", OrderStatus.Cancelled, 7, 18, 2),
            Sample("ЗК-4114", "Спортивные маты для школьного зала", OrderStatus.Shipped, 6, 10, 43),
            Sample("ЗК-4115", "Набор стеклянных банок для специй", OrderStatus.Created, 5, 12),
            Sample("ЗК-4116", "Термопринтер и рулоны этикеток", OrderStatus.Shipped, 4, 16, 19),
            Sample("ЗК-4117", "Планшет для выездного инженера", OrderStatus.Created, 3, 14),
            Sample("ЗК-4118", "Зимние перчатки для складской бригады", OrderStatus.Shipped, 2, 8, 11),
            Sample("ЗК-4119", "Саженцы яблони для сада", OrderStatus.Created, 2, 15),
            Sample("ЗК-4120", "Подставки для мониторов в офис", OrderStatus.Created, 1, 10));

        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
