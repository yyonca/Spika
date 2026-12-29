import { Component, computed, input } from '@angular/core';
import { DatePipe } from '@angular/common';
import { MebProfile } from '../../core/models/school.models';

interface Fact { label: string; value: string; lacking?: boolean; }

// Okulun MEB sitesindeki fiziki durum beyanını kısa bir künye olarak gösterir
@Component({
  selector: 'app-meb-profile',
  imports: [DatePipe],
  templateUrl: './meb-profile.component.html',
  styleUrls: ['./meb-profile.component.css']
})
export class MebProfileComponent {
  profile = input.required<MebProfile>();

  facts = computed<Fact[]>(() => {
    const p = this.profile();
    const facts: Fact[] = [];
    const perTeacher = p.studentCount && p.teacherCount ? Math.round(p.studentCount / p.teacherCount) : null;
    const perClassroom = p.studentCount && p.classroomCount ? Math.round(p.studentCount / p.classroomCount) : null;

    if (p.teacherCount !== null) {
      facts.push({ label: 'Öğretmen', value: perTeacher ? `${p.teacherCount} (öğretmen başına ${perTeacher} öğrenci)` : `${p.teacherCount}` });
    }
    if (p.classroomCount !== null) {
      facts.push({ label: 'Derslik', value: perClassroom ? `${p.classroomCount} (derslik başına ${perClassroom} öğrenci)` : `${p.classroomCount}` });
    }
    facts.push({ label: 'İnternet', value: p.hasInternet ? p.internet! : 'Yok', lacking: !p.hasInternet });
    facts.push({ label: 'BT sınıfı', value: p.computerLabCount ? 'Var' : 'Yok', lacking: !p.computerLabCount });
    facts.push({
      label: 'Kütüphane',
      value: p.libraryCount ? (p.bookCount ? `Var, ${p.bookCount} kitap` : 'Var') : (p.bookCount ? `Yok (${p.bookCount} kitap)` : 'Yok'),
      lacking: !p.libraryCount
    });
    if (p.heating) facts.push({ label: 'Isınma', value: p.heating });
    if (p.distanceToDistrictKm !== null) facts.push({ label: 'İlçe merkezine', value: `${p.distanceToDistrictKm} km` });
    return facts;
  });
}
