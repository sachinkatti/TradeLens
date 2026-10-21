import { Route, Routes } from "react-router-dom";
import Layout from "./components/Layout";
import ProtectedRoute from "./components/ProtectedRoute";
import DashboardPage from "./pages/DashboardPage";
import LoginPage from "./pages/LoginPage";
import NotFoundPage from "./pages/NotFoundPage";
import PerformancePage from "./pages/PerformancePage";
import PicksPage from "./pages/PicksPage";
import RegisterPage from "./pages/RegisterPage";
import SettingsPage from "./pages/SettingsPage";
import TradesPage from "./pages/TradesPage";

export default function App() {
    return (
        <Routes>
            {/* Public pages */}
            <Route path="/login" element={<LoginPage />} />
            <Route path="/register" element={<RegisterPage />} />

            {/* Everything below needs a signed-in user */}
            <Route element={<ProtectedRoute />}>
                <Route element={<Layout />}>
                    <Route index element={<DashboardPage />} />
                    <Route path="picks" element={<PicksPage />} />
                    <Route path="trades" element={<TradesPage />} />
                    <Route path="performance" element={<PerformancePage />} />
                    <Route path="settings" element={<SettingsPage />} />
                    <Route path="*" element={<NotFoundPage />} />
                </Route>
            </Route>
        </Routes>
    );
}