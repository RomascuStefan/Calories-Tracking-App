import { useState } from 'react';
import { useData, Meal, MealItem } from '../contexts/DataContext';
import { Button } from '../components/ui/button';
import { Input } from '../components/ui/input';
import { Label } from '../components/ui/label';
import { Card, CardContent, CardHeader, CardTitle } from '../components/ui/card';
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle, DialogTrigger } from '../components/ui/dialog';
import { Edit2, Trash2, Plus, Star, X } from 'lucide-react';
import { format } from 'date-fns';

export function Meals() {
  const { foods, meals, addMeal, updateMeal, deleteMeal } = useData();
  const [isDialogOpen, setIsDialogOpen] = useState(false);
  const [editingMeal, setEditingMeal] = useState<Meal | null>(null);
  const [mealName, setMealName] = useState('');
  const [mealDate, setMealDate] = useState(format(new Date(), 'yyyy-MM-dd'));
  const [selectedItems, setSelectedItems] = useState<MealItem[]>([]);

  const favoriteFoods = foods.filter((f) => f.isFavorite);
  const regularFoods = foods.filter((f) => !f.isFavorite);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (selectedItems.length === 0) {
      alert('Add at least one food to the meal');
      return;
    }

    const normalizedMealName = mealName.trim();
    if (!normalizedMealName) {
      alert('Meal name is required');
      return;
    }


    const mealData = {
      name: normalizedMealName,
      date: mealDate,
      items: selectedItems,
    };

    if (editingMeal) {
      await updateMeal(editingMeal.id, mealData);;
    } else {
      await addMeal(mealData);
    }

    resetForm();
    setIsDialogOpen(false);
  };

  const resetForm = () => {
    setMealName('');
    setMealDate(format(new Date(), 'yyyy-MM-dd'));
    setSelectedItems([]);
    setEditingMeal(null);
  };

  const handleEdit = (meal: Meal) => {
    setEditingMeal(meal);
    setMealName(meal.name);
    setMealDate(meal.date);
    setSelectedItems(meal.items);
    setIsDialogOpen(true);
  };

  const handleDelete = async (id: number) => {
    if (confirm('Are you sure you want to delete this meal?')) {
      await deleteMeal(id);
    }
  };

  const handleDialogClose = (open: boolean) => {
    setIsDialogOpen(open);
    if (!open) {
      resetForm();
    }
  };

  const addFoodToMeal = (foodId: number) => {
    const existing = selectedItems.find((item) => item.foodId === foodId);
    if (existing) {
      alert('This food is already added');
      return;
    }
    setSelectedItems([...selectedItems, { foodId, quantity: 100 }]);
  };

  const updateItemQuantity = (foodId: number, quantity: number) => {
    setSelectedItems(
      selectedItems.map((item) =>
        item.foodId === foodId ? { ...item, quantity } : item
      )
    );
  };

  const removeItemFromMeal = (foodId: number) => {
    setSelectedItems(selectedItems.filter((item) => item.foodId !== foodId));
  };

  const calculateMealNutrition = (meal: Meal) => {
    let calories = 0;
    let protein = 0;
    let fat = 0;
    let carbs = 0;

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

    return {
      calories: calories.toFixed(1),
      protein: protein.toFixed(1),
      fat: fat.toFixed(1),
      carbs: carbs.toFixed(1),
    };
  };

  return (
    <div className="max-w-6xl mx-auto space-y-6">
      <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
        <div>
          <h1 className="text-2xl md:text-3xl">Meals</h1>
          <p className="text-muted-foreground">Manage your meals</p>
        </div>

        <Dialog open={isDialogOpen} onOpenChange={handleDialogClose}>
          <DialogTrigger asChild>
            <Button className="gap-2">
              <Plus className="w-4 h-4" />
              Add Meal
            </Button>
          </DialogTrigger>
          <DialogContent className="max-w-3xl max-h-[90vh] overflow-y-auto">
            <DialogHeader>
              <DialogTitle>
                {editingMeal ? 'Edit Meal' : 'New Meal'}
              </DialogTitle>
              <DialogDescription>
                Set the meal name, date, and foods included in this meal.
              </DialogDescription>
            </DialogHeader>
            <form onSubmit={handleSubmit} className="space-y-6">
              <div className="grid gap-4 sm:grid-cols-2">
                <div className="space-y-2">
                  <Label htmlFor="meal-name">Meal Name</Label>
                  <Input
                    id="meal-name"
                    value={mealName}
                    onChange={(e) => setMealName(e.target.value)}
                    placeholder="e.g. Breakfast, Lunch"
                    required
                  />
                </div>
                <div className="space-y-2">
                  <Label htmlFor="meal-date">Date</Label>
                  <Input
                    id="meal-date"
                    type="date"
                    value={mealDate}
                    onChange={(e) => setMealDate(e.target.value)}
                    required
                  />
                </div>
              </div>

              {/* Selected Items */}
              {selectedItems.length > 0 && (
                <div className="space-y-2">
                  <Label>Added foods</Label>
                  <div className="space-y-2">
                    {selectedItems.map((item) => {
                      const food = foods.find((f) => f.id === item.foodId);
                      if (!food) return null;
                      return (
                        <div
                          key={item.foodId}
                          className="flex items-center gap-2 p-3 bg-muted rounded-lg"
                        >
                          <div className="flex-1">
                            <div className="font-medium">{food.name}</div>
                            <div className="text-sm text-muted-foreground">
                              {food.calories} cal / 100g
                            </div>
                          </div>
                          <div className="flex items-center gap-2">
                            <Input
                              type="number"
                              value={item.quantity}
                              onChange={(e) =>
                                updateItemQuantity(
                                  item.foodId,
                                  parseFloat(e.target.value) || 0
                                )
                              }
                              className="w-24"
                              min="0"
                              step="1"
                            />
                            <span className="text-sm text-muted-foreground">g</span>
                            <Button
                              type="button"
                              variant="ghost"
                              size="icon"
                              onClick={() => removeItemFromMeal(item.foodId)}
                            >
                              <X className="w-4 h-4" />
                            </Button>
                          </div>
                        </div>
                      );
                    })}
                  </div>
                </div>
              )}

              {/* Food Selection */}
              <div className="space-y-4">
                <Label>Add foods</Label>

                {/* Favorite Foods */}
                {favoriteFoods.length > 0 && (
                  <div className="space-y-2">
                    <div className="flex items-center gap-2 text-sm text-muted-foreground">
                      <Star className="w-4 h-4 fill-yellow-400 text-yellow-400" />
                      <span>Favorites</span>
                    </div>
                    <div className="grid gap-2 sm:grid-cols-2">
                      {favoriteFoods.map((food) => (
                        <Button
                          key={food.id}
                          type="button"
                          variant="outline"
                          className="justify-start h-auto p-3"
                          onClick={() => addFoodToMeal(food.id)}
                          disabled={selectedItems.some(
                            (item) => item.foodId === food.id
                          )}
                        >
                          <div className="text-left">
                            <div className="font-medium">{food.name}</div>
                            <div className="text-xs text-muted-foreground">
                              {food.calories} cal
                            </div>
                          </div>
                        </Button>
                      ))}
                    </div>
                  </div>
                )}

                {/* Regular Foods */}
                {regularFoods.length > 0 && (
                  <div className="space-y-2">
                    <div className="text-sm text-muted-foreground">
                      All foods
                    </div>
                    <div className="grid gap-2 sm:grid-cols-2">
                      {regularFoods.map((food) => (
                        <Button
                          key={food.id}
                          type="button"
                          variant="outline"
                          className="justify-start h-auto p-3"
                          onClick={() => addFoodToMeal(food.id)}
                          disabled={selectedItems.some(
                            (item) => item.foodId === food.id
                          )}
                        >
                          <div className="text-left">
                            <div className="font-medium">{food.name}</div>
                            <div className="text-xs text-muted-foreground">
                              {food.calories} cal
                            </div>
                          </div>
                        </Button>
                      ))}
                    </div>
                  </div>
                )}
              </div>

              <div className="flex gap-2 justify-end pt-4 border-t">
                <Button
                  type="button"
                  variant="outline"
                  onClick={() => handleDialogClose(false)}
                >
                  Cancel
                </Button>
                <Button type="submit">
                  {editingMeal ? 'Save' : 'Add'}
                </Button>
              </div>
            </form>
          </DialogContent>
        </Dialog>
      </div>

      {meals.length === 0 ? (
        <Card>
          <CardContent className="py-12 text-center">
            <p className="text-muted-foreground">
              No meals added yet. Click the button above to add your first meal.
            </p>
          </CardContent>
        </Card>
      ) : (
        <div className="grid gap-4 lg:grid-cols-2">
          {meals.map((meal) => {
            const nutrition = calculateMealNutrition(meal);
            return (
              <Card key={meal.id}>
                <CardHeader>
                  <div className="flex items-start justify-between gap-2">
                    <div>
                      <CardTitle>{meal.name}</CardTitle>
                      <p className="text-sm text-muted-foreground">
                        {format(new Date(meal.date), 'dd MMM yyyy')}
                      </p>
                    </div>
                    <div className="flex gap-1">
                      <Button
                        variant="ghost"
                        size="icon"
                        onClick={() => handleEdit(meal)}
                      >
                        <Edit2 className="w-4 h-4" />
                      </Button>
                      <Button
                        variant="ghost"
                        size="icon"
                        onClick={() => handleDelete(meal.id)}
                        className="text-destructive hover:bg-destructive hover:text-destructive-foreground"
                      >
                        <Trash2 className="w-4 h-4" />
                      </Button>
                    </div>
                  </div>
                </CardHeader>
                <CardContent className="space-y-4">
                  <div className="text-2xl text-primary">
                    {nutrition.calories} cal
                  </div>
                  <div className="grid grid-cols-3 gap-2 text-sm">
                    <div>
                      <div className="text-muted-foreground">Protein</div>
                      <div>{nutrition.protein}g</div>
                    </div>
                    <div>
                      <div className="text-muted-foreground">Fat</div>
                      <div>{nutrition.fat}g</div>
                    </div>
                    <div>
                      <div className="text-muted-foreground">Carbs</div>
                      <div>{nutrition.carbs}g</div>
                    </div>
                  </div>
                  <div className="space-y-2 pt-2 border-t">
                    <div className="text-sm font-medium">Foods:</div>
                    {meal.items.map((item) => {
                      const food = foods.find((f) => f.id === item.foodId);
                      if (!food) return null;
                      return (
                        <div
                          key={item.foodId}
                          className="flex justify-between text-sm"
                        >
                          <span className="text-muted-foreground">
                            {food.name}
                          </span>
                          <span>{item.quantity}g</span>
                        </div>
                      );
                    })}
                  </div>
                </CardContent>
              </Card>
            );
          })}
        </div>
      )}
    </div>
  );
}