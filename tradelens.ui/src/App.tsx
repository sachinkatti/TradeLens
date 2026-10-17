import { useEffect, useState } from "react";
import { deleteTrade, getTrades } from "./api/tradeApi";
import type { Trade } from "./types/trade";
import TradeForm from "./components/TradeForm";
import TradeTable, { calcPnl } from "./components/TradeTable";
import SignalPanel from "./components/SignalPanel";
import R1Panel from "./components/R1Panel";
import "./App.css";

export default function App() {
    const [trades, setTrades] = useState<Trade[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    const loadTrades = async () => {
        try {
            setTrades(await getTrades());
            setError("");
        } catch {
            setError("Cannot reach the API. Is TradeLens.API running?");
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        loadTrades();
    }, []);

    const handleDelete = async (tradeId: number) => {
        await deleteTrade(tradeId);
        loadTrades();
    };

    // Calculations: must be INSIDE the component, after `trades` exists
    const closed = trades.filter((t) => calcPnl(t) !== null);
    const totalPnl = closed.reduce((sum, t) => sum + (calcPnl(t) ?? 0), 0);
    const wins = closed.filter((t) => (calcPnl(t) ?? 0) > 0).length;
    const winRate = closed.length ? Math.round((wins / closed.length) * 100) : 0;

    return (
        <div className="container">
            <div className="header">
                <h1>TradeLens</h1>
                <span>Trading Journal &amp; Analytics</span>
            </div>

            <div className="stats">
                <div className="stat"><p>Total Trades</p><strong>{trades.length}</strong></div>
                <div className="stat">
                    <p>Total P&amp;L (closed)</p>
                    <strong className={totalPnl >= 0 ? "profit" : "loss"}>
                        ₹{totalPnl.toLocaleString("en-IN", { minimumFractionDigits: 2 })}
                    </strong>
                </div>
                <div className="stat"><p>Win Rate</p><strong>{winRate}%</strong></div>
            </div>

            <div className="card">
                <h2>Add Trade</h2>
                <TradeForm onAdded={loadTrades} />
            </div>

            <div className="card">
                <h2>Your Trades</h2>
                {loading && <p>Loading...</p>}
                {error && <p className="error">{error}</p>}
                {!loading && !error && <TradeTable trades={trades} onDelete={handleDelete} />}
            </div>

            <R1Panel />
            <SignalPanel />
        </div>
    );
}