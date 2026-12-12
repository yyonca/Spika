export type SchoolType = 'Kindergarten' | 'Primary' | 'Secondary' | 'High';
export type NeedCategory = 'Books' | 'Technology' | 'Stationery' | 'Toys' | 'Clothing' | 'Other';
export type NeedStatus = 'Open' | 'PartiallyFulfilled' | 'Fulfilled';

// Backend enum sıralarıyla birebir aynı olmalı (Spika.Domain/Enums)
export const SCHOOL_TYPES: { value: number; key: SchoolType; label: string }[] = [
  { value: 0, key: 'Kindergarten', label: 'Anaokulu' },
  { value: 1, key: 'Primary', label: 'İlkokul' },
  { value: 2, key: 'Secondary', label: 'Ortaokul' },
  { value: 3, key: 'High', label: 'Lise' }
];

export const NEED_CATEGORIES: { value: number; key: NeedCategory; label: string }[] = [
  { value: 0, key: 'Books', label: 'Kitap' },
  { value: 1, key: 'Technology', label: 'Teknoloji' },
  { value: 2, key: 'Stationery', label: 'Kırtasiye' },
  { value: 3, key: 'Toys', label: 'Oyuncak' },
  { value: 4, key: 'Clothing', label: 'Giyim' },
  { value: 5, key: 'Other', label: 'Diğer' }
];

export const NEED_STATUS_LABELS: Record<NeedStatus, string> = {
  Open: 'Açık',
  PartiallyFulfilled: 'Kısmen karşılandı',
  Fulfilled: 'Karşılandı'
};

export const schoolTypeLabel = (key: string) => SCHOOL_TYPES.find(t => t.key === key)?.label ?? key;
export const needCategoryLabel = (key: string) => NEED_CATEGORIES.find(c => c.key === key)?.label ?? key;

export interface School {
  id: string;
  name: string;
  type: SchoolType;
  studentCount: number;
  province: string;
  district: string;
  latitude: number;
  longitude: number;
  isVerified: boolean;
  isDigitallyReady: boolean;
  openNeedsCount: number;
  needScore: number;
  scoreFactors: NeedScoreFactor[];
}

// Açıklanabilir ihtiyaç puanının bir etkeni (backend Spika.Domain/Services/NeedScoreCalculator)
export interface NeedScoreFactor {
  name: string;
  points: number;
  maxPoints: number;
  explanation: string;
}

export interface Need {
  id: string;
  category: NeedCategory;
  itemName: string;
  quantity: number;
  fulfilledQuantity: number;
  reservedQuantity: number;
  ageGroup: string;
  status: NeedStatus;
  onlyNewOrLightlyUsed: boolean;
  noSmallParts: boolean;
  cleanAndComplete: boolean;
}

export interface SchoolDetail extends Omit<School, 'openNeedsCount' | 'needScore' | 'scoreFactors'> {
  needs: Need[];
}

export interface PendingSchool {
  id: string;
  name: string;
  province: string;
  district: string;
  latitude: number;
  longitude: number;
  studentCount: number;
  managerEmail: string;
  createdAt: string;
}

export interface AdminStats {
  pendingSchools: number;
  verifiedSchools: number;
  pendingMentors: number;
  users: number;
}

export interface PendingMentor {
  mentorId: string;
  fullName: string;
  email: string;
  expertise: string;
  gradeLevels: string;
  createdAt: string;
}

// Bağış (backend Spika.Domain/Enums sıralarıyla aynı)
export const DELIVERY_METHODS: { value: number; key: string; label: string; description: string }[] = [
  { value: 0, key: 'CargoToWarehouse', label: 'Kargoyla depoya gönder', description: 'Paketi kargoya verirsin; depoda kontrol edilip rotaya eklenir.' },
  { value: 1, key: 'DropOffPoint', label: 'Teslim noktasına bırak', description: 'Paketi en yakın Spika teslim noktasına kendin bırakırsın.' }
];

export const ITEM_CONDITIONS: { value: number; key: string; label: string }[] = [
  { value: 0, key: 'New', label: 'Yeni' },
  { value: 1, key: 'LightlyUsed', label: 'Az kullanılmış' },
  { value: 2, key: 'Used', label: 'Kullanılmış' }
];

export const DONATION_STATUS_LABELS: Record<string, string> = {
  Created: 'Oluşturuldu',
  AtWarehouse: 'Depoda',
  Inspected: 'Kontrol edildi',
  InTransit: 'Yolda',
  Delivered: 'Teslim edildi',
  RejectedAtWarehouse: 'Depoda reddedildi',
  RejectedBySchool: 'Okul reddetti',
  Cancelled: 'İptal edildi'
};

export const deliveryMethodLabel = (key: string) => DELIVERY_METHODS.find(m => m.key === key)?.label ?? key;
export const itemConditionLabel = (key: string) => ITEM_CONDITIONS.find(c => c.key === key)?.label ?? key;

// Bağışlanabilecek kalan miktar: karşılanmamış ve rezerve edilmemiş kısım (backend ile aynı kural)
export const remainingQuantity = (need: Need) => Math.max(need.quantity - need.fulfilledQuantity - need.reservedQuantity, 0);

export interface CreateDonationRequest {
  schoolId: string;
  deliveryMethod: number;
  isAnonymous: boolean;
  items: { needId: string; quantity: number; itemCondition: number }[];
}

export interface MyDonation {
  id: string;
  packageCode: string;
  schoolName: string;
  schoolProvince: string;
  status: string;
  deliveryMethod: string;
  isAnonymous: boolean;
  createdAt: string;
  items: { itemName: string; quantity: number; condition: string }[];
}
