using Microsoft.EntityFrameworkCore;
using OrderTracking.Models;

namespace OrderTracking.DAL;

public static class OrderSeeder
{
    private const int OrderCount = 20;

    public static async Task SeedAsync(AppDbContext dbContext)
    {
        var orders = CreateDemoOrders();
        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        await dbContext.Database.ExecuteSqlRawAsync("""LOCK TABLE "Orders" IN SHARE ROW EXCLUSIVE MODE""");
        await dbContext.Orders.ExecuteDeleteAsync();
        dbContext.Orders.AddRange(orders);
        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private static Order[] CreateDemoOrders()
    {
        (string Description, string Unit)[] products =
        [
            ("Бумага А4 для бухгалтерии", "уп."),
            ("Картриджи для принтеров в офисе", "шт."),
            ("Торцевые ключи для мастерской", "компл."),
            ("Плитка для отделки кухни", "уп."),
            ("Ткань для пошива штор", "м"),
            ("Велосипедные покрышки для проката", "шт."),
            ("Стеллажи для архива", "шт."),
            ("Настольные лампы для читального зала", "шт."),
            ("Сменные фильтры для питьевой воды", "шт."),
            ("Коробки для переезда", "уп."),
            ("Складные столы для выставки", "шт."),
            ("Кофейные зёрна для кофейни", "кг"),
            ("Полки для теплицы", "шт."),
            ("Посуда для столовой", "компл."),
            ("Спортивные маты для школьного зала", "шт."),
            ("Банки для хранения специй", "шт."),
            ("Этикетки для термопринтера", "рул."),
            ("Планшеты для выездных инженеров", "шт."),
            ("Рабочие перчатки для склада", "пар"),
            ("Саженцы яблони для сада", "шт.")
        ];

        var random = Random.Shared;
        var now = DateTime.UtcNow;
        var statuses = Enum.GetValues<OrderStatus>();
        random.Shuffle(products);
        var orders = new Order[OrderCount];
        for (var index = 0; index < orders.Length; index++)
        {
            var status = index < statuses.Length ? statuses[index] : statuses[random.Next(statuses.Length)];
            var ageMinutes = random.Next(1, 30 * 24 * 60);
            var createdAt = now.AddMinutes(-ageMinutes);
            var updatedAt = status == OrderStatus.Created
                ? createdAt
                : createdAt.AddMinutes(random.Next(1, ageMinutes + 1));

            var (description, unit) = products[index];
            var number = $"ЗК-{createdAt:yyMMdd}-{random.Next(100000, 1000000)}-{index + 1:D2}";
            orders[index] = Order.FromHistory(number, $"{description} — {random.Next(1, 10)} {unit}",
                status, createdAt, updatedAt);
        }
        random.Shuffle(orders);
        return orders;
    }
}
