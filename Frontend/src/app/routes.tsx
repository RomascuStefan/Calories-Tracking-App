import { createBrowserRouter, Navigate } from 'react-router';
import { Login } from './pages/Login';
import { Dashboard } from './pages/Dashboard';
import { Foods } from './pages/Foods';
import { Meals } from './pages/Meals';
import { Summary } from './pages/Summary';
import { Layout } from './components/Layout';

// Protected Route Wrapper
function ProtectedRoute({ children }: { children: React.ReactNode }) {
  const user = localStorage.getItem('user');
  if (!user) {
    return <Navigate to="/login" replace />;
  }
  return <Layout>{children}</Layout>;
}

// Public Route Wrapper (redirect if already logged in)
function PublicRoute({ children }: { children: React.ReactNode }) {
  const user = localStorage.getItem('user');
  if (user) {
    return <Navigate to="/" replace />;
  }
  return <>{children}</>;
}

export const router = createBrowserRouter([
  {
    path: '/login',
    element: (
      <PublicRoute>
        <Login />
      </PublicRoute>
    ),
  },
  {
    path: '/',
    element: (
      <ProtectedRoute>
        <Dashboard />
      </ProtectedRoute>
    ),
  },
  {
    path: '/foods',
    element: (
      <ProtectedRoute>
        <Foods />
      </ProtectedRoute>
    ),
  },
  {
    path: '/meals',
    element: (
      <ProtectedRoute>
        <Meals />
      </ProtectedRoute>
    ),
  },
  {
    path: '/summary',
    element: (
      <ProtectedRoute>
        <Summary />
      </ProtectedRoute>
    ),
  },
  {
    path: '*',
    element: <Navigate to="/" replace />,
  },
]);
