export interface DishDto {
  id: number;
  name: string;
  description: string;
  kiloCalories?: number | null;
  price: number;
}

export interface RestaurantDto {
  id: number;
  name: string;
  description: string;
  category: string;
  hasDelivery: boolean;
  city?: string | null;
  street?: string | null;
  postalCode?: string | null;
  dishes: DishDto[];
}

export interface RestaurantPayload {
  id?: number;
  name: string;
  description: string;
  category: string;
  hasDelivery: boolean;
  contactEmail: string;
  contactNumber: string;
  city: string;
  street: string;
  postalCode: string;
}

export interface LoginResponse {
  tokenType: string;
  accessToken: string;
  expiresIn: number;
  refreshToken: string;
}

export const CATEGORIES = ['Italian', 'Chinese', 'Mexican', 'Indian', 'French', 'Japanese'] as const;
export const ROLES = ['Admin', 'Owner', 'User'] as const;
export const PHONE_PATTERN = /^\+?[1-9]\d{1,14}$/;
