import { Navigate, Outlet, useLocation } from "react-router-dom";
import { useAuth } from "../auth/useAuth";

interface Props {
    roles?: string[];   // optional: only these roles may enter (used for admin pages later)
}

export default function ProtectedRoute({ roles }: Props) {
    const { user, loading } = useAuth();
    const location = useLocation();

    if (loading) return <div className="center-screen">Loading...</div>;

    if (!user) return <Navigate to="/login" replace state={{ from: location.pathname }} />;

    if (roles && !roles.some((r) => user.roles.includes(r))) return <Navigate to="/" replace />;

    return <Outlet />;
}