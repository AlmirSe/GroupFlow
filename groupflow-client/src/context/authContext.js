import { createContext } from 'react'

/** holds { user, isAdmin, login, register, logout }. read it with the useAuth() hook */
export const AuthContext = createContext(null)