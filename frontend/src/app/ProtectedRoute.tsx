import { Navigate, Outlet } from "react-router-dom";
import { getDemoUser } from "../lib/storage";

export default function ProtectedRoute() {
  return getDemoUser() ? <Outlet /> : <Navigate to="/login" replace />;
}