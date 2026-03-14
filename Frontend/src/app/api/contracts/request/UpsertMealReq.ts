import type { CreateMealReq } from './CreateMealReq';

export interface UpsertMealReq {
  name?: string;
  items: CreateMealReq[];
}
