import { apiFetch } from './httpClient';
import type { AddFoodReq } from './contracts/request/AddFoodReq';
import type { PatchFoodReq } from './contracts/request/PatchFoodReq';
import type { FoodResp } from './contracts/response/FoodResp';

export function getFoods() {
  return apiFetch<FoodResp[]>('/Food');
}

export function addFood(req: AddFoodReq) {
  return apiFetch<FoodResp>('/Food', {
    method: 'POST',
    body: JSON.stringify(req),
  });
}

export function patchFood(foodId: number, req: PatchFoodReq) {
  return apiFetch<FoodResp>(`/Food/${foodId}`, {
    method: 'PATCH',
    body: JSON.stringify(req),
  });
}

export function deleteFood(foodId: number) {
  return apiFetch<void>(`/Food/${foodId}`, {
    method: 'DELETE',
  });
}

export function toggleFoodFavourite(foodId: number) {
  return apiFetch<FoodResp>(`/Food/${foodId}/favourite`, {
    method: 'PATCH',
  });
}
