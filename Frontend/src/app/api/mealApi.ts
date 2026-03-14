import { apiFetch } from './httpClient';
import type { UpsertMealReq } from './contracts/request/UpsertMealReq';
import type { MealResp } from './contracts/response/MealResp';
import type { SummaryResp } from './contracts/response/SummaryResp';

export function getMeals(date?: string) {
  const suffix = date ? `?date=${encodeURIComponent(date)}` : '';
  return apiFetch<MealResp[]>(`/Meal${suffix}`);
}

function isBadRequest(error: unknown) {
  return error instanceof Error && error.message.includes('Request failed with 400');
}


export async function createMeal(req: UpsertMealReq) {
  try {
    return await apiFetch<MealResp>('/Meal', {
      method: 'POST',
      body: JSON.stringify(req),
    });
  } catch (error) {
    if (!isBadRequest(error)) {
      throw error;
    }

    return apiFetch<MealResp>('/Meal', {
      method: 'POST',
      body: JSON.stringify(req.items),
    });
  }
}

export async function patchMeal(mealId: number, req: UpsertMealReq) {
  try {
    return await apiFetch<MealResp>(`/Meal/${mealId}`, {
      method: 'PATCH',
      body: JSON.stringify(req),
    });
  } catch (error) {
    if (!isBadRequest(error)) {
      throw error;
    }

    return apiFetch<MealResp>(`/Meal/${mealId}`, {
      method: 'PATCH',
      body: JSON.stringify(req.items),
    });
  }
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
