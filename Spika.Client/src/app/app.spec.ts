import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { AuthService } from './core/services/auth.service';

describe('App', () => {
  beforeEach(async () => {
    localStorage.clear();
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])]
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should hide the top bar when nobody is logged in', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('.topbar')).toBeNull();
  });

  it('should show the user name, Turkish role and logout button when logged in', async () => {
    TestBed.inject(AuthService).currentUser.set({
      id: '1',
      fullName: 'Melisa Baş',
      email: 'donor@spika.com',
      role: 'Donor',
      token: 'token'
    });
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const topbar = (fixture.nativeElement as HTMLElement).querySelector('.topbar');
    expect(topbar?.textContent).toContain('Melisa Baş');
    expect(topbar?.textContent).toContain('Bağışçı');
    expect(topbar?.querySelector('.logout-btn')?.textContent).toContain('Çıkış yap');
  });
});
