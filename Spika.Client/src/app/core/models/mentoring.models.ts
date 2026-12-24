// Backend MentoringDtos.cs ile birebir; tarihler UTC ISO metni olarak gelir

export type SlotStatus = 'Open' | 'Booked' | 'Completed' | 'Expired';

export const SLOT_STATUS_LABELS: Record<SlotStatus, string> = {
  Open: 'Açık',
  Booked: 'Rezerve edildi',
  Completed: 'Tamamlandı',
  Expired: 'Boş geçti'
};

export interface MentorProfile {
  fullName: string;
  expertise: string;
  gradeLevels: string;
  isVerified: boolean;
  totalHours: number;
  openSlots: number;
  upcomingSessions: number;
  completedSessions: number;
  averageRating: number | null;
}

export interface MentorSlot {
  id: string;
  startTime: string;
  endTime: string;
  status: SlotStatus;
  schoolName: string | null;
  topic: string | null;
}

export interface MentorSession {
  reservationId: string;
  startTime: string;
  endTime: string;
  schoolName: string;
  province: string;
  district: string;
  topic: string;
  meetingLink: string | null;
  isCompleted: boolean;
  rating: number | null;
  comment: string | null;
}

export interface AvailableSlot {
  slotId: string;
  mentorName: string;
  expertise: string;
  gradeLevels: string;
  startTime: string;
  endTime: string;
  mentorRating: number | null;
}

export interface SchoolReservation {
  reservationId: string;
  startTime: string;
  endTime: string;
  mentorName: string;
  expertise: string;
  topic: string;
  meetingLink: string | null;
  isCompleted: boolean;
  rating: number | null;
  comment: string | null;
}

export function stars(rating: number): string {
  return '★'.repeat(rating) + '☆'.repeat(5 - rating);
}
