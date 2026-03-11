import { apiFetch } from './httpClient';
import type { CreateMealReq } from './contracts/request/CreateMealReq';
import type { MealResp } from './contracts/response/MealResp';
import type { SummaryResp } from './contracts/response/SummaryResp';

export function getMeals(date?: string) {
  const suffix = date ? `?date=${encodeURIComponent(date)}` : '';
  return apiFetch<MealResp[]>(`/Meal${suffix}`);
}

export function createMeal(req: CreateMealReq[]) {
  return apiFetch<MealResp>('/Meal', {
    method: 'POST',
    body: JSON.stringify(req),
  });
}

export function patchMeal(mealId: number, req: CreateMealReq[]) {
  return apiFetch<MealResp>(`/Meal/${mealId}`, {
    method: 'PATCH',
    body: JSON.stringify(req),
  });
}

export function deleteMeal(mealId: number) {
  return apiFetch<void>(`/Meal/${mealId}`, {
    method: 'DELETE',
  });
}

export function getSummary(from?: string, to?: string) {
  const params = new URLSearchParams();
  if (from) params.set('from', from);
  if (to) params.set('to', to);
  const suffix = params.toString() ? `?${params.toString()}` : '';
  return apiFetch<SummaryResp[]>(`/Meal/summary${suffix}`);
}
