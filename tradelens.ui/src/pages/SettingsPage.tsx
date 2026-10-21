export default function SettingsPage() {
    return (
        <>
            <h1 className="page-title">Settings</h1>
            <div className="card">
                <h2>Appearance</h2>
                <p>Use the button at the top right to switch between light and dark mode. Your choice is remembered.</p>
            </div>
            <div className="card">
                <h2>Account and alerts</h2>
                <p className="empty">Profile, plan and alert settings arrive in Phases 1, 5 and 6.</p>
            </div>
        </>
    );
}