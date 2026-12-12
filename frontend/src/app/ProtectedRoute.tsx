import { Navigate, Outlet } from "react-router-dom";
import { getDemoUser } from "../lib/storage";
import { hasApiSession, isApiConfigured } from "../lib/api";

export default function ProtectedRoute() {
  const authenticated = isApiConfigured() ? hasApiSession() : Boolean(getDemoUser());
  return authenticated ? <Outlet /> : <Navigate to="/login" replace />;
}
