import type { MealItemResp } from './MealItemResp';

export interface MealResp {
  id: number;
  name: string;
  createdAt: string;
  items: MealItemResp[];
}
