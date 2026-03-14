import { createContext, useContext, useEffect, useMemo, useState, ReactNode } from 'react';
import * as foodApi from '../api/foodApi';
import * as mealApi from '../api/mealApi';
import type { FoodResp } from '../api/contracts/response/FoodResp';
import type { MealResp } from '../api/contracts/response/MealResp';

export interface Food {
  id: number;
  name: string;
  calories: number;
  protein: number;
  fat: number;
  carbs: number;
  isFavorite: boolean;
}

export interface MealItem {
  foodId: number;
  quantity: number;
}

export interface Meal {
  id: number;
  name: string;
  items: MealItem[];
  date: string;
}

interface DataContextType {
  foods: Food[];
  meals: Meal[];
  addFood: (food: Omit<Food, 'id'>) => Promise<void>;
  updateFood: (id: number, food: Partial<Food>) => Promise<void>;
  deleteFood: (id: number) => Promise<void>;
  toggleFavorite: (id: number) => Promise<void>;
  addMeal: (meal: Omit<Meal, 'id'>) => Promise<void>;
  updateMeal: (id: number, meal: Partial<Meal>) => Promise<void>;
  deleteMeal: (id: number) => Promise<void>;
  getMealsByDateRange: (startDate: string, endDate: string) => Meal[];
  reloadData: () => Promise<void>;
}

const DataContext = createContext<DataContextType | undefined>(undefined);

function mapFood(apiFood: FoodResp): Food {
  return {
    id: apiFood.id,
    name: apiFood.name,
    calories: apiFood.calories,
    protein: apiFood.protein,
    fat: apiFood.fat,
    carbs: apiFood.carbs,
    isFavorite: apiFood.isFavourite,
  };
}

function mapMeal(apiMeal: MealResp): Meal {
  return {
    id: apiMeal.id,
    name: apiMeal.name,
    date: apiMeal.createdAt.slice(0, 10),
    items: apiMeal.items.map((item) => ({
      foodId: item.foodId,
      quantity: item.quantityGrams,
    })),
  };
}

function toUpsertMealReq(meal: { name?: string; items: MealItem[] }) {
  return {
    name: meal.name,
    items: meal.items.map((item) => ({
      foodId: item.foodId,
      qnty: item.quantity,
    })),
  };
}


export function DataProvider({ children }: { children: ReactNode }) {
  const [foods, setFoods] = useState<Food[]>([]);
  const [meals, setMeals] = useState<Meal[]>([]);

  const reloadData = async () => {
    const [foodData, mealData] = await Promise.all([foodApi.getFoods(), mealApi.getMeals()]);
    setFoods(foodData.map(mapFood));
    setMeals(mealData.map(mapMeal));
  };

  useEffect(() => {
    if (localStorage.getItem('auth')) {
      reloadData().catch(() => {
        setFoods([]);
        setMeals([]);
      });
    }
  }, []);

  const addFood = async (food: Omit<Food, 'id'>) => {
    const created = await foodApi.addFood({
      name: food.name,
      calories: food.calories,
      protein: food.protein,
      fat: food.fat,
      carbs: food.carbs,
    });

    setFoods((prev) => [...prev, mapFood(created)]);
  };

  const updateFood = async (id: number, updates: Partial<Food>) => {
    const updated = await foodApi.patchFood(id, {
      name: updates.name,
      calories: updates.calories,
      protein: updates.protein,
      fat: updates.fat,
      carbs: updates.carbs,
    });

    setFoods((prev) => prev.map((food) => (food.id === id ? mapFood(updated) : food)));
  };

  const deleteFood = async (id: number) => {
    await foodApi.deleteFood(id);
    setFoods((prev) => prev.filter((food) => food.id !== id));
  };

  const toggleFavorite = async (id: number) => {
    const updated = await foodApi.toggleFoodFavourite(id);
    setFoods((prev) => prev.map((food) => (food.id === id ? mapFood(updated) : food)));
  };

  const addMeal = async (meal: Omit<Meal, 'id'>) => {
    const created = await mealApi.createMeal(toUpsertMealReq(meal));
    setMeals((prev) => [mapMeal(created), ...prev]);
  };


  const updateMeal = async (id: number, updates: Partial<Meal>) => {
    const current = meals.find((meal) => meal.id === id);
    if (!current) {
      return;
    }

    const merged = {
      ...current,
      ...updates,
      items: updates.items ?? current.items,
    };

    const updated = await mealApi.patchMeal(id, toUpsertMealReq(merged));
    setMeals((prev) => prev.map((meal) => (meal.id === id ? mapMeal(updated) : meal)));
  };


  const deleteMeal = async (id: number) => {
    await mealApi.deleteMeal(id);
    setMeals((prev) => prev.filter((meal) => meal.id !== id));
  };

  const getMealsByDateRange = (startDate: string, endDate: string) => {
    return meals.filter((meal) => meal.date >= startDate && meal.date <= endDate);
  };
  const value = useMemo(
    () => ({
      foods,
      meals,
      addFood,
      updateFood,
      deleteFood,
      toggleFavorite,
      addMeal,
      updateMeal,
      deleteMeal,
      getMealsByDateRange,
      reloadData,
    }),
    [foods, meals],
  );

  return <DataContext.Provider value={value}>{children}</DataContext.Provider>;
}

export function useData() {
  const context = useContext(DataContext);
  if (!context) {
    throw new Error('useData must be used within DataProvider');
  }
  return context;
}

