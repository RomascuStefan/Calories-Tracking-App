import { createContext, useContext, useState, ReactNode } from 'react';

export interface Food {
  id: string;
  name: string;
  calories: number;
  protein: number;
  fat: number;
  carbs: number;
  isFavorite: boolean;
}

export interface MealItem {
  foodId: string;
  quantity: number;
}

export interface Meal {
  id: string;
  name: string;
  items: MealItem[];
  date: string;
}

interface DataContextType {
  foods: Food[];
  meals: Meal[];
  addFood: (food: Omit<Food, 'id'>) => void;
  updateFood: (id: string, food: Partial<Food>) => void;
  deleteFood: (id: string) => void;
  toggleFavorite: (id: string) => void;
  addMeal: (meal: Omit<Meal, 'id'>) => void;
  updateMeal: (id: string, meal: Partial<Meal>) => void;
  deleteMeal: (id: string) => void;
  getMealsByDateRange: (startDate: string, endDate: string) => Meal[];
}

const DataContext = createContext<DataContextType | undefined>(undefined);

// Mock data inițial
const initialFoods: Food[] = [
  {
    id: '1',
    name: 'Piept de pui',
    calories: 165,
    protein: 31,
    fat: 3.6,
    carbs: 0,
    isFavorite: true,
  },
  {
    id: '2',
    name: 'Orez brun',
    calories: 111,
    protein: 2.6,
    fat: 0.9,
    carbs: 23,
    isFavorite: true,
  },
  {
    id: '3',
    name: 'Broccoli',
    calories: 55,
    protein: 3.7,
    fat: 0.6,
    carbs: 11.2,
    isFavorite: false,
  },
  {
    id: '4',
    name: 'Banană',
    calories: 89,
    protein: 1.1,
    fat: 0.3,
    carbs: 23,
    isFavorite: false,
  },
];

const initialMeals: Meal[] = [
  {
    id: '1',
    name: 'Mic dejun',
    items: [
      { foodId: '4', quantity: 2 },
    ],
    date: '2026-03-10',
  },
  {
    id: '2',
    name: 'Prânz',
    items: [
      { foodId: '1', quantity: 200 },
      { foodId: '2', quantity: 150 },
      { foodId: '3', quantity: 100 },
    ],
    date: '2026-03-10',
  },
];

export function DataProvider({ children }: { children: ReactNode }) {
  const [foods, setFoods] = useState<Food[]>(initialFoods);
  const [meals, setMeals] = useState<Meal[]>(initialMeals);

  const addFood = (food: Omit<Food, 'id'>) => {
    const newFood: Food = {
      ...food,
      id: Date.now().toString(),
    };
    setFoods((prev) => [...prev, newFood]);
  };

  const updateFood = (id: string, updates: Partial<Food>) => {
    setFoods((prev) =>
      prev.map((food) => (food.id === id ? { ...food, ...updates } : food))
    );
  };

  const deleteFood = (id: string) => {
    setFoods((prev) => prev.filter((food) => food.id !== id));
  };

  const toggleFavorite = (id: string) => {
    setFoods((prev) =>
      prev.map((food) =>
        food.id === id ? { ...food, isFavorite: !food.isFavorite } : food
      )
    );
  };

  const addMeal = (meal: Omit<Meal, 'id'>) => {
    const newMeal: Meal = {
      ...meal,
      id: Date.now().toString(),
    };
    setMeals((prev) => [...prev, newMeal]);
  };

  const updateMeal = (id: string, updates: Partial<Meal>) => {
    setMeals((prev) =>
      prev.map((meal) => (meal.id === id ? { ...meal, ...updates } : meal))
    );
  };

  const deleteMeal = (id: string) => {
    setMeals((prev) => prev.filter((meal) => meal.id !== id));
  };

  const getMealsByDateRange = (startDate: string, endDate: string) => {
    return meals.filter(
      (meal) => meal.date >= startDate && meal.date <= endDate
    );
  };

  return (
    <DataContext.Provider
      value={{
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
      }}
    >
      {children}
    </DataContext.Provider>
  );
}

export function useData() {
  const context = useContext(DataContext);
  if (!context) {
    throw new Error('useData must be used within DataProvider');
  }
  return context;
}
