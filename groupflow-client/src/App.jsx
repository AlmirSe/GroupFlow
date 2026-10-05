import { Route, Routes } from 'react-router-dom'
import { Layout } from './components/Layout'
import { DashboardPage } from './pages/DashboardPage'
import { CoursesPage } from './pages/CoursesPage'
import { LoginPage } from './pages/LoginPage'
import { NotFoundPage } from './pages/NotFoundPage'

// All routes (pages) in the app.
export default function App() {
  return (
    <Routes>
      {/* Login has its own full-screen design, without the menu */}
      <Route path="/login" element={<LoginPage />} />

      {/* Pages shown inside the shared Layout (menu + footer) */}
      <Route element={<Layout />}>
        <Route index element={<DashboardPage />} />
        <Route path="courses" element={<CoursesPage />} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  )
}