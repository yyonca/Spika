import { HttpErrorResponse } from '@angular/common/http';

// Backend ProblemDetails yanıtından kullanıcıya gösterilecek mesajları çıkarır.
// Doğrulama hatalarında alan bazlı mesajlar `errors` içinde gelir.
export function getErrorMessages(err: unknown, fallback = 'Bir hata oluştu. Lütfen tekrar deneyin.'): string[] {
  if (!(err instanceof HttpErrorResponse)) return [fallback];
  if (err.status === 0) return ['Sunucuya ulaşılamıyor. API çalışıyor mu?'];

  const body = err.error;
  if (body?.errors && typeof body.errors === 'object') {
    const messages = Object.values(body.errors as Record<string, string[]>).flat();
    if (messages.length) return messages;
  }
  return [body?.detail || body?.title || fallback];
}
