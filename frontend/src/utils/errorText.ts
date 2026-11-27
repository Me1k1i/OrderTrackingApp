export function errorText(error: unknown): string {
  if (error instanceof TypeError) {
    return "Не удалось связаться с сервером";
  }
  return error instanceof Error ? error.message : "Не удалось выполнить запрос";
}
