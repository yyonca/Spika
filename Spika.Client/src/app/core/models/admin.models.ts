// Backend AdminDtos.cs ile birebir; tarihler UTC ISO metni olarak gelir

export interface SystemOverview {
  users: { total: number; admins: number; schoolManagers: number; mentors: number; donors: number };
  schools: { verified: number; pending: number; rejected: number; totalStudents: number; mebListed: number };
  needs: { items: number; quantity: number; fulfilled: number; reserved: number };
  donations: {
    total: number;
    awaitingShipment: number;
    shipped: number;
    delivered: number;
    rejectedBySchool: number;
    cancelled: number;
    overdue: number;
    deliveredItemQuantity: number;
    donors: number;
  };
  mentoring: {
    verifiedMentors: number;
    pendingMentors: number;
    openSlots: number;
    upcomingSessions: number;
    awaitingCompletion: number;
    completedSessions: number;
    mentorHours: number;
    averageRating: number | null;
  };
  schoolActivity: SchoolActivity[];
}

export type SchoolStatus = 'Verified' | 'Pending' | 'Rejected';

export const SCHOOL_STATUS_LABELS: Record<SchoolStatus, string> = {
  Verified: 'Doğrulandı',
  Pending: 'Onay bekliyor',
  Rejected: 'Reddedildi'
};

export interface SchoolActivity {
  id: string;
  name: string;
  province: string;
  district: string;
  studentCount: number;
  status: SchoolStatus;
  managerEmail: string;
  needQuantity: number;
  fulfilledQuantity: number;
  reservedQuantity: number;
  activeDonations: number;
  deliveredDonations: number;
  mentorSessions: number;
  completedMentorSessions: number;
}

export type SessionState = 'Upcoming' | 'AwaitingCompletion' | 'Completed' | 'Reviewed';

export const SESSION_STATE_LABELS: Record<SessionState, string> = {
  Upcoming: 'Yaklaşan',
  AwaitingCompletion: 'Tamamlanma bekliyor',
  Completed: 'Tamamlandı',
  Reviewed: 'Değerlendirildi'
};

export interface MentorActivity {
  mentorId: string;
  fullName: string;
  email: string;
  expertise: string;
  gradeLevels: string;
  isVerified: boolean;
  joinedAt: string;
  totalHours: number;
  slotsOffered: number;
  openSlots: number;
  expiredSlots: number;
  upcomingSessions: number;
  awaitingCompletion: number;
  completedSessions: number;
  schoolsServed: number;
  averageRating: number | null;
  reviewCount: number;
  lastSessionAt: string | null;
  sessions: MentorActivitySession[];
}

export interface MentorActivitySession {
  reservationId: string;
  startTime: string;
  endTime: string;
  schoolName: string;
  province: string;
  district: string;
  topic: string;
  state: SessionState;
  rating: number | null;
  comment: string | null;
}

// Yüzde; payda sıfırsa 0
export function percent(part: number, whole: number): number {
  return whole > 0 ? Math.round((part / whole) * 100) : 0;
}

// MEB okul listesi (backend MebDtos.cs)
export interface MebSchoolListItem {
  institutionCode: string;
  name: string;
  type: string;
  province: string;
  district: string;
  segeRank: number | null;
  studentCount: number | null;
  teacherCount: number | null;
  classroomCount: number | null;
  hasInternet: boolean;
  internet: string | null;
  computerLabCount: number | null;
  libraryCount: number | null;
  bookCount: number | null;
  distanceToDistrictKm: number | null;
  isLocationApproximate: boolean;
  registeredSchoolId: string | null;
  sourceUrl: string | null;
}

export interface MebDistrictOption {
  province: string;
  district: string;
  segeRank: number | null;
  schools: number;
}

export interface MebSchoolPage {
  items: MebSchoolListItem[];
  totalCount: number;
  page: number;
  pageSize: number;
  summary: {
    schools: number;
    registered: number;
    students: number;
    withoutInternet: number;
    withoutComputerLab: number;
    withoutLibrary: number;
  };
  districts: MebDistrictOption[];
}

export interface MebSchoolFilter {
  province?: string;
  district?: string;
  search?: string;
  registered?: boolean | null;
  noInternet?: boolean;
  noComputerLab?: boolean;
  sort?: 'sege' | 'students' | 'name';
  page?: number;
  pageSize?: number;
}
