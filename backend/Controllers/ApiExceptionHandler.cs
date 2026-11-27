using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace OrderTracking.Controllers;

public sealed class ApiExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception error, CancellationToken token)
    {
        var (code, title) = error switch
        {
            OrderTracking.Messaging.PublicationException => (503, "Изменение сохранено. Доставка уведомления не подтверждена."),
            KeyNotFoundException => (404, "Заказ не найден"),
            DbUpdateConcurrencyException => (409, "Заказ уже изменён. Обновите страницу."),
            DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } }
                => (409, "Заказ с таким номером уже существует"),
            _ => (500, "Не удалось выполнить запрос")
        };
        await Results.Problem(statusCode: code, title: title).ExecuteAsync(context);
        return true;
    }
}
