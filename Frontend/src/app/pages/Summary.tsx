import { useState } from 'react';
import { useData } from '../contexts/DataContext';
import { Card, CardContent, CardHeader, CardTitle } from '../components/ui/card';
import { Label } from '../components/ui/label';
import { Input } from '../components/ui/input';
import { format, startOfDay, endOfDay, isFuture, parseISO } from 'date-fns';
import { Calendar, TrendingUp } from 'lucide-react';

export function Summary() {
  const { foods, getMealsByDateRange } = useData();
  const today = format(new Date(), 'yyyy-MM-dd');
  const [startDate, setStartDate] = useState(today);
  const [endDate, setEndDate] = useState(today);

  const maxDate = today;

  const handleStartDateChange = (date: string) => {
    if (isFuture(parseISO(date))) {
      return;
    }
    setStartDate(date);
    if (date > endDate) {
      setEndDate(date);
    }
  };

  const handleEndDateChange = (date: string) => {
    if (isFuture(parseISO(date))) {
      return;
    }
    setEndDate(date);
    if (date < startDate) {
      setStartDate(date);
    }
  };

  const meals = getMealsByDateRange(startDate, endDate);

  const calculateTotalNutrition = () => {
    let calories = 0;
    let protein = 0;
    let fat = 0;
    let carbs = 0;

    meals.forEach((meal) => {
      meal.items.forEach((item) => {
        const food = foods.find((f) => f.id === item.foodId);
        if (food) {
          const multiplier = item.quantity / 100;
          calories += food.calories * multiplier;
          protein += food.protein * multiplier;
          fat += food.fat * multiplier;
          carbs += food.carbs * multiplier;
        }
      });
    });

    return {
      calories: calories.toFixed(1),
      protein: protein.toFixed(1),
      fat: fat.toFixed(1),
      carbs: carbs.toFixed(1),
    };
  };

  const nutrition = calculateTotalNutrition();

  const getDayCount = () => {
    const start = startOfDay(parseISO(startDate));
    const end = endOfDay(parseISO(endDate));
    const diffTime = Math.abs(end.getTime() - start.getTime());
    const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
    return diffDays;
  };

  const dayCount = getDayCount();
  const avgCalories = dayCount > 0 ? (parseFloat(nutrition.calories) / dayCount).toFixed(1) : '0';

  return (
    <div className="max-w-4xl mx-auto space-y-6">
      <div>
        <h1 className="text-2xl md:text-3xl">Summary</h1>
        <p className="text-muted-foreground">
          View your nutrition progress
        </p>
      </div>

      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <Calendar className="w-5 h-5" />
            Date Range
          </CardTitle>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-2">
              <Label htmlFor="start-date">Start date</Label>
              <Input
                id="start-date"
                type="date"
                value={startDate}
                onChange={(e) => handleStartDateChange(e.target.value)}
                max={maxDate}
              />
            </div>
            <div className="space-y-2">
              <Label htmlFor="end-date">End date</Label>
              <Input
                id="end-date"
                type="date"
                value={endDate}
                onChange={(e) => handleEndDateChange(e.target.value)}
                max={maxDate}
              />
            </div>
          </div>
          <div className="text-sm text-muted-foreground">
            {dayCount === 1
              ? 'Showing data for one day'
              : `Showing data for ${dayCount} days`}
          </div>
        </CardContent>
      </Card>

      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <Card>
          <CardHeader className="pb-3">
            <CardTitle className="text-sm text-muted-foreground">
              Total Calories
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl">{nutrition.calories}</div>
            <p className="text-xs text-muted-foreground mt-1">kcal</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-3">
            <CardTitle className="text-sm text-muted-foreground">
              Total Protein
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl">{nutrition.protein}</div>
            <p className="text-xs text-muted-foreground mt-1">grams</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-3">
            <CardTitle className="text-sm text-muted-foreground">
              Total Fat
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl">{nutrition.fat}</div>
            <p className="text-xs text-muted-foreground mt-1">grams</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="pb-3">
            <CardTitle className="text-sm text-muted-foreground">
              Total Carbs
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="text-3xl">{nutrition.carbs}</div>
            <p className="text-xs text-muted-foreground mt-1">grams</p>
          </CardContent>
        </Card>
      </div>

      {dayCount > 1 && (
        <Card>
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <TrendingUp className="w-5 h-5" />
              Daily Average
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
              <div>
                <div className="text-sm text-muted-foreground">Calories</div>
                <div className="text-2xl">{avgCalories}</div>
                <div className="text-xs text-muted-foreground">kcal/day</div>
              </div>
              <div>
                <div className="text-sm text-muted-foreground">Protein</div>
                <div className="text-2xl">
                  {(parseFloat(nutrition.protein) / dayCount).toFixed(1)}
                </div>
                <div className="text-xs text-muted-foreground">g/day</div>
              </div>
              <div>
                <div className="text-sm text-muted-foreground">Fat</div>
                <div className="text-2xl">
                  {(parseFloat(nutrition.fat) / dayCount).toFixed(1)}
                </div>
                <div className="text-xs text-muted-foreground">g/day</div>
              </div>
              <div>
                <div className="text-sm text-muted-foreground">Carbs</div>
                <div className="text-2xl">
                  {(parseFloat(nutrition.carbs) / dayCount).toFixed(1)}
                </div>
                <div className="text-xs text-muted-foreground">g/day</div>
              </div>
            </div>
          </CardContent>
        </Card>
      )}

      <Card>
        <CardHeader>
          <CardTitle>Meals in selected period</CardTitle>
        </CardHeader>
        <CardContent>
          {meals.length === 0 ? (
            <p className="text-muted-foreground text-center py-8">
              No meals recorded in this period
            </p>
          ) : (
            <div className="space-y-3">
              {meals.map((meal) => (
                <div
                  key={meal.id}
                  className="flex flex-col sm:flex-row sm:items-center justify-between gap-2 p-3 bg-muted rounded-lg"
                >
                  <div>
                    <div className="font-medium">{meal.name}</div>
                    <div className="text-sm text-muted-foreground">
                      {format(parseISO(meal.date), 'dd MMM yyyy')} • {meal.items.length}{' '}
                      {meal.items.length === 1 ? 'food' : 'foods'}
                    </div>
                  </div>
                  <div className="text-right">
                    <div className="font-medium">
                      {(() => {
                        let cal = 0;
                        meal.items.forEach((item) => {
                          const food = foods.find((f) => f.id === item.foodId);
                          if (food) {
                            cal += (food.calories * item.quantity) / 100;
                          }
                        });
                        return cal.toFixed(1);
                      })()}{' '}
                      kcal
                    </div>
                  </div>
                </div>
              ))}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}