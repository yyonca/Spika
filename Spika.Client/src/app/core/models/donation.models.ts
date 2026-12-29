// Bağış ve kargo modelleri (backend Spika.Application/DTOs/DonationDtos.cs, enum sıraları Spika.Domain/Enums ile aynı)
// Depo yoktur: bağışçı paketi kargoyla doğrudan okulun adresine gönderir.

export type DonationStatus = 'AwaitingShipment' | 'Shipped' | 'Delivered' | 'RejectedBySchool' | 'Cancelled';
export type TrackingCheck = 'NotChecked' | 'Verified' | 'Invalid';

export const DONATION_STATUS_LABELS: Record<DonationStatus, string> = {
  AwaitingShipment: 'Kargo bekleniyor',
  Shipped: 'Kargoya verildi',
  Delivered: 'Teslim edildi',
  RejectedBySchool: 'Okul reddetti',
  Cancelled: 'İptal edildi'
};

// Ana akışın adımları; çıkış durumları (ret, iptal) ayrıca gösterilir
export const DONATION_FLOW: DonationStatus[] = ['AwaitingShipment', 'Shipped', 'Delivered'];

export const statusLabel = (s: string) => DONATION_STATUS_LABELS[s as DonationStatus] ?? s;

export const TRACKING_CHECK_LABELS: Record<TrackingCheck, string> = {
  NotChecked: 'Kontrol edilmedi',
  Verified: 'Doğrulandı',
  Invalid: 'Hatalı'
};

// Kargo firmalarının API'leri kurumsal sözleşme gerektirdiği için takip elle, firmanın sitesinden yapılır
export const CARGO_COMPANIES: { value: number; key: string; label: string; site: string | null }[] = [
  { value: 0, key: 'ArasKargo', label: 'Aras Kargo', site: 'https://www.araskargo.com.tr' },
  { value: 1, key: 'YurticiKargo', label: 'Yurtiçi Kargo', site: 'https://www.yurticikargo.com' },
  { value: 2, key: 'MngKargo', label: 'MNG Kargo', site: 'https://www.mngkargo.com.tr' },
  { value: 3, key: 'PttKargo', label: 'PTT Kargo', site: 'https://www.ptt.gov.tr' },
  { value: 4, key: 'SuratKargo', label: 'Sürat Kargo', site: 'https://www.suratkargo.com.tr' },
  { value: 5, key: 'Other', label: 'Diğer', site: null }
];

export const cargoLabel = (key: string | null) => CARGO_COMPANIES.find(c => c.key === key)?.label ?? key ?? '';
export const cargoSite = (key: string | null) => CARGO_COMPANIES.find(c => c.key === key)?.site ?? null;

export const ITEM_CONDITIONS: { value: number; key: string; label: string }[] = [
  { value: 0, key: 'New', label: 'Yeni' },
  { value: 1, key: 'LightlyUsed', label: 'Az kullanılmış' },
  { value: 2, key: 'Used', label: 'Kullanılmış' }
];

export const itemConditionLabel = (key: string) => ITEM_CONDITIONS.find(c => c.key === key)?.label ?? key;

export interface CreateDonationRequest {
  schoolId: string;
  isAnonymous: boolean;
  items: { needId: string; quantity: number; itemCondition: number }[];
}

export interface CreateDonationResult {
  packageCode: string;
  schoolName: string;
  shippingAddress: string;
}

export interface DonationItemSummary {
  itemName: string;
  quantity: number;
  condition: string;
}

export interface DonationHistoryEntry {
  oldStatus: DonationStatus;
  newStatus: DonationStatus;
  changedBy: string;
  reason: string | null;
  changedAt: string;
}

export interface MyDonation {
  id: string;
  packageCode: string;
  schoolName: string;
  schoolProvince: string;
  shippingAddress: string;
  status: DonationStatus;
  isAnonymous: boolean;
  createdAt: string;
  cargoCompany: string | null;
  trackingNumber: string | null;
  shippedAt: string | null;
  deliveredAt: string | null;
  trackingCheck: TrackingCheck;
  canEditTracking: boolean;
  canCancel: boolean;
  autoCancelAt: string | null;
  items: DonationItemSummary[];
  history: DonationHistoryEntry[];
}

export interface IncomingDonation {
  id: string;
  donorName: string;
  status: DonationStatus;
  createdAt: string;
  cargoCompany: string | null;
  trackingNumber: string | null;
  shippedAt: string | null;
  deliveredAt: string | null;
  canRespond: boolean;
  items: DonationItemSummary[];
  history: DonationHistoryEntry[];
}

export interface Shipment {
  id: string;
  packageCode: string;
  donorName: string;
  isAnonymous: boolean;
  schoolName: string;
  schoolProvince: string;
  status: DonationStatus;
  createdAt: string;
  daysWaiting: number;
  isOverdue: boolean;
  cargoCompany: string | null;
  trackingNumber: string | null;
  shippedAt: string | null;
  deliveredAt: string | null;
  trackingCheck: TrackingCheck;
  trackingCheckedAt: string | null;
  itemCount: number;
  history: DonationHistoryEntry[];
}

// Ret ya da iptal gerekçesi: son durum değişikliğinin açıklaması
export const finalReason = (d: { status: DonationStatus; history: DonationHistoryEntry[] }) =>
  d.status === 'RejectedBySchool' || d.status === 'Cancelled' ? d.history.at(-1)?.reason ?? null : null;
