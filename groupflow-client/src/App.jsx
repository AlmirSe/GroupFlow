import { Route, Routes } from 'react-router-dom'
import { Layout } from './components/Layout'
import { ProtectedRoute } from './components/ProtectedRoute'
import DashboardPage from './pages/DashboardPage'
import { CoursesPage } from './pages/CoursesPage'
import { CourseFormPage } from './pages/CourseFormPage'
import { GroupsPage } from './pages/GroupsPage'
import { GroupFormPage } from './pages/GroupFormPage'
import { MembersPage } from './pages/MembersPage'
import { MemberFormPage } from './pages/MemberFormPage'
import { LoginPage } from './pages/LoginPage'
import { RegisterPage } from './pages/RegisterPage'
import { NotFoundPage } from './pages/NotFoundPage'

// All routes (pages) in the app.
export default function App() {
  return (
    <Routes>
      {/* Public pages */}
      <Route path="/login" element={<LoginPage />} />
      <Route path="/register" element={<RegisterPage />} />

      {/* Only for logged-in users */}
      <Route element={<ProtectedRoute />}>
        <Route element={<Layout />}>
          <Route index element={<DashboardPage />} />
          <Route path="courses" element={<CoursesPage />} />
                    <Route path="courses/:courseId/groups" element={<GroupsPage />} />
                              <Route path="courses/:courseId/groups/new" element={<GroupFormPage />} />

          {/* Only for teachers (Admin role) */}
          <Route element={<ProtectedRoute requireAdmin />}>
            <Route path="courses/new" element={<CourseFormPage />} />
            <Route path="courses/:id/edit" element={<CourseFormPage />} />
            <Route path="groups/:id/edit" element={<GroupFormPage />} />
            <Route path="members" element={<MembersPage />} />
            <Route path="members/new" element={<MemberFormPage />} />
            <Route path="members/:id/edit" element={<MemberFormPage />} />
          </Route>

          <Route path="*" element={<NotFoundPage />} />
        </Route>
      </Route>
    </Routes>
  )
}