import { Link } from 'react-router';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../components/ui/card';
import { Button } from '../components/ui/button';
import { Apple, Utensils, BarChart3, ArrowRight } from 'lucide-react';

export function Dashboard() {
  const features = [
    {
      title: 'Foods',
      description: 'Manage your food database',
      icon: Apple,
      path: '/foods',
      color: 'text-green-600 dark:text-green-400',
    },
    {
      title: 'Meals',
      description: 'Create and track your daily meals',
      icon: Utensils,
      path: '/meals',
      color: 'text-blue-600 dark:text-blue-400',
    },
    {
      title: 'Summary',
      description: 'View your progress and statistics',
      icon: BarChart3,
      path: '/summary',
      color: 'text-purple-600 dark:text-purple-400',
    },
  ];

  return (
    <div className="max-w-4xl mx-auto space-y-6">
      <div className="text-center space-y-2">
        <h1 className="text-3xl">Welcome to CalorieTracker</h1>
        <p className="text-muted-foreground">
          Select a section to get started
        </p>
      </div>

      <div className="grid gap-4 md:grid-cols-3">
        {features.map((feature) => {
          const Icon = feature.icon;
          return (
            <Card key={feature.path} className="hover:shadow-lg transition-shadow">
              <CardHeader>
                <div className={`w-12 h-12 rounded-full bg-muted flex items-center justify-center mb-2 ${feature.color}`}>
                  <Icon className="w-6 h-6" />
                </div>
                <CardTitle>{feature.title}</CardTitle>
                <CardDescription>{feature.description}</CardDescription>
              </CardHeader>
              <CardContent>
                <Link to={feature.path}>
                  <Button variant="outline" className="w-full gap-2">
                    Open
                    <ArrowRight className="w-4 h-4" />
                  </Button>
                </Link>
              </CardContent>
            </Card>
          );
        })}
      </div>
    </div>
  );
}