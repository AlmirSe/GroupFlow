   import { useContext } from 'react'
   import { AuthContext } from '../context/authContext'

   /** Gives any component access to the logged-in user and login/logout. */
   export function useAuth() {
     const context = useContext(AuthContext)
     if (!context) throw new Error('useAuth must be used inside <AuthProvider>.')
     return context
   }