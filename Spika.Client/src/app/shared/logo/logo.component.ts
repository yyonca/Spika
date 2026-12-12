import { Component, input } from '@angular/core';

// Spika logosu: yanında küçük bir yıldız olan buğday başağı (Spica, Başak takımyıldızının en parlak yıldızı)
@Component({
  selector: 'app-logo',
  template: `
    <span class="logo" [style.font-size.px]="size()">
      <svg viewBox="0 0 32 32" aria-hidden="true" [attr.width]="size() * 1.4" [attr.height]="size() * 1.4">
        <path d="M14 30 C14 22 14 14 15 6" fill="none" stroke="#E8B04B" stroke-width="1.6" stroke-linecap="round" />
        <g fill="#E8B04B">
          <ellipse cx="15" cy="6" rx="1.8" ry="3.2" />
          <ellipse cx="11.6" cy="11" rx="1.7" ry="3" transform="rotate(-35 11.6 11)" />
          <ellipse cx="17.8" cy="10.6" rx="1.7" ry="3" transform="rotate(35 17.8 10.6)" />
          <ellipse cx="11.4" cy="16.4" rx="1.7" ry="3" transform="rotate(-35 11.4 16.4)" />
          <ellipse cx="17.6" cy="16" rx="1.7" ry="3" transform="rotate(35 17.6 16)" />
          <ellipse cx="11.6" cy="21.8" rx="1.6" ry="2.8" transform="rotate(-35 11.6 21.8)" />
          <ellipse cx="17.2" cy="21.4" rx="1.6" ry="2.8" transform="rotate(35 17.2 21.4)" />
        </g>
        <path d="M25 3 L25.9 5.6 L28.5 6.5 L25.9 7.4 L25 10 L24.1 7.4 L21.5 6.5 L24.1 5.6 Z" fill="#93C5FD" />
      </svg>
      <span class="name">Spika</span>
    </span>
  `,
  styles: [`
    .logo { display: inline-flex; align-items: center; gap: 0.35rem; font-family: var(--font-heading); font-weight: 700; color: inherit; }
  `]
})
export class LogoComponent {
  size = input(18);
}
