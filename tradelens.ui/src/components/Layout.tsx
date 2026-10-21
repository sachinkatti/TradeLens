import { NavLink, Outlet } from "react-router-dom";
import { useTheme } from "../hooks/useTheme";

const links = [
    { to: "/", label: "Dashboard", end: true },
    { to: "/picks", label: "Picks", end: false },
    { to: "/trades", label: "Trades", end: false },
    { to: "/performance", label: "Performance", end: false },
    { to: "/settings", label: "Settings", end: false },
];

export default function Layout() {
    const { theme, toggle } = useTheme();

    return (
        <div className="shell">
            <aside className="sidebar">
                <div className="brand">TradeLens</div>
                <nav>
                    {links.map((l) => (
                        <NavLink
                            key={l.to}
                            to={l.to}
                            end={l.end}
                            className={({ isActive }) => (isActive ? "nav-link active" : "nav-link")}
                        >
                            {l.label}
                        </NavLink>
                    ))}
                </nav>
                <p className="sidebar-note">Screener output is not investment advice.</p>
            </aside>

            <div className="main">
                <header className="topbar">
                    <span className="sub">Trading Journal &amp; Analytics</span>
                    <button className="btn btn-ghost" onClick={toggle}>
                        {theme === "light" ? "Dark mode" : "Light mode"}
                    </button>
                </header>
                <main className="content">
                    <Outlet />   {/* the current page appears here */}
                </main>
            </div>
        </div>
    );
}