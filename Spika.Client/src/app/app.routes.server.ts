import { RenderMode, ServerRoute } from '@angular/ssr';

// Oturum bilgisi tarayıcıdaki localStorage'da tutulduğu için sayfalar istemci tarafında render edilir.
export const serverRoutes: ServerRoute[] = [
  {
    path: '**',
    renderMode: RenderMode.Client
  }
];
