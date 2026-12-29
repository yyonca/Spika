import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Observable, catchError, debounceTime, distinctUntilChanged, map, of, startWith, switchMap } from 'rxjs';
import { AuthResponse, AuthService, MebSchoolLookup } from '../../core/services/auth.service';
import { getErrorMessages } from '../../core/utils/http-error';
import { schoolTypeLabel } from '../../core/models/school.models';

// E-posta yazılırken MEB listesinde yapılan sorgunun durumu
type MebLookupState =
  | { state: 'idle' }
  | { state: 'loading' }
  | { state: 'found'; school: MebSchoolLookup }
  | { state: 'error'; message: string };

type RegisterRole = 'Donor' | 'SchoolManager' | 'Mentor';

const DONOR_ROLE = 1; // Backend UserRole.Donor

const SCHOOL_FIELDS = ['studentCount', 'address'] as const;

// Okul yetkilisi okulun MEB kurumsal adresiyle kayıt olur (backend MebSchoolRegistry ile aynı kural)
const MEB_EMAIL = /^\d{5,8}@meb\.k12\.tr$/i;
const MENTOR_FIELDS = ['expertise', 'gradeLevels'] as const;

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css']
})
export class RegisterComponent {
  private authService = inject(AuthService);
  private router = inject(Router);

  selectedRole = signal<RegisterRole>('Donor');
  errors = signal<string[]>([]);
  saving = signal(false);
  mebLookup = signal<MebLookupState>({ state: 'idle' });
  readonly typeLabel = schoolTypeLabel;

  // Okul listede yoksa ya da zaten kayıtlıysa form gönderilmez (backend de aynı kuralla reddeder)
  mebBlocked = computed(() => {
    const l = this.mebLookup();
    return this.selectedRole() === 'SchoolManager'
      && (l.state === 'error' || l.state === 'loading' || (l.state === 'found' && l.school.isRegistered));
  });

  // Tek form: hesap alanları tüm rollerde ortaktır (sekme değişince kaybolmaz),
  // role özgü alanlar yalnızca o rol seçiliyken etkin olur ve doğrulamaya katılır.
  form = inject(FormBuilder).nonNullable.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(100)]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    studentCount: [40, [Validators.required, Validators.min(1)]],
    address: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(500)]],
    expertise: ['', [Validators.required, Validators.maxLength(200)]],
    gradeLevels: ['', [Validators.required, Validators.maxLength(100)]]
  });

  constructor() {
    this.setRole('Donor');

    // Okul yöneticisi sekmesinde geçerli bir MEB adresi yazılınca okul MEB listesinde aranır
    this.form.controls.email.valueChanges.pipe(
      startWith(this.form.controls.email.value),
      debounceTime(350),
      // Rol de anahtara girer: bağışçı sekmesinde yazılan adres, okul sekmesine geçince yeniden sorgulanır
      map(v => ({ email: v.trim(), role: this.selectedRole() })),
      distinctUntilChanged((a, b) => a.email === b.email && a.role === b.role),
      switchMap(({ email, role }) => {
        if (role !== 'SchoolManager' || !MEB_EMAIL.test(email)) {
          return of<MebLookupState>({ state: 'idle' });
        }
        this.mebLookup.set({ state: 'loading' });
        return this.authService.lookupMebSchool(email).pipe(
          map(school => ({ state: 'found', school }) as MebLookupState),
          catchError(err => of<MebLookupState>({ state: 'error', message: getErrorMessages(err, 'Okul sorgulanamadı.')[0] }))
        );
      }),
      takeUntilDestroyed()
    ).subscribe(result => {
      this.mebLookup.set(result);
      if (result.state === 'found' && !result.school.isRegistered) this.prefill(result.school);
    });
  }

  // MEB'deki öğrenci sayısı ve adres öneri olarak doldurulur; yetkili güncel bilgiyle değiştirebilir
  private prefill(school: MebSchoolLookup) {
    const { studentCount, address } = this.form.controls;
    if (school.studentCount && studentCount.pristine) studentCount.setValue(school.studentCount);
    if (school.address && !address.value.trim()) address.setValue(school.address);
  }

  setRole(role: RegisterRole) {
    this.selectedRole.set(role);
    this.errors.set([]);
    SCHOOL_FIELDS.forEach(name => this.toggle(name, role === 'SchoolManager'));
    MENTOR_FIELDS.forEach(name => this.toggle(name, role === 'Mentor'));

    const email = this.form.controls.email;
    email.setValidators(role === 'SchoolManager'
      ? [Validators.required, Validators.pattern(MEB_EMAIL), Validators.maxLength(100)]
      : [Validators.required, Validators.email, Validators.maxLength(100)]);
    email.updateValueAndValidity(); // valueChanges tetiklenir; okul sorgusu yeni role göre yenilenir
    if (role !== 'SchoolManager') this.mebLookup.set({ state: 'idle' });
  }

  get emailValue() {
    return this.form.controls.email.value.trim();
  }

  onSubmit() {
    if (this.form.invalid || this.mebBlocked()) return;
    this.errors.set([]);
    this.saving.set(true);

    const v = this.form.getRawValue();
    const account = { fullName: v.fullName, email: v.email, password: v.password };

    let request$: Observable<AuthResponse>;
    let target: string;
    switch (this.selectedRole()) {
      case 'SchoolManager':
        request$ = this.authService.registerSchoolManager({
          ...account,
          studentCount: v.studentCount,
          address: v.address
        });
        target = '/okul/panel';
        break;
      case 'Mentor':
        request$ = this.authService.registerMentor({ ...account, expertise: v.expertise, gradeLevels: v.gradeLevels });
        target = '/mentor';
        break;
      default:
        request$ = this.authService.register({ ...account, role: DONOR_ROLE });
        target = '/bagisci/okullar';
    }

    request$.subscribe({
      next: () => this.router.navigate([target]),
      error: (err: unknown) => {
        this.saving.set(false);
        this.errors.set(getErrorMessages(err, 'Kayıt başarısız.'));
      }
    });
  }

  private toggle(name: (typeof SCHOOL_FIELDS)[number] | (typeof MENTOR_FIELDS)[number], enabled: boolean) {
    const control = this.form.controls[name];
    if (enabled) control.enable();
    else control.disable();
  }
}
