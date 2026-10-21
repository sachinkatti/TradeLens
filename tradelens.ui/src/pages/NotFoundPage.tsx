import { Link } from "react-router-dom";

export default function NotFoundPage() {
    return (
        <div className="card">
            <h2>Page not found</h2>
            <p>That address does not exist. <Link to="/" className="link">Go to the dashboard</Link></p>
        </div>
    );
}