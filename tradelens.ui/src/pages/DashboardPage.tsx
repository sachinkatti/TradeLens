import { useQuery } from "@tanstack/react-query";
import { Link } from "react-router-dom";
import { getErrorMessage } from "../api/client";
import { getR1Picks } from "../api/signalApi";
import { getTrades } from "../api/tradeApi";
import { calcPnl } from "../components/TradeTable";

const inr = (n: number) => n.toLocaleString("en-IN");

export default function DashboardPage() {
    const trades = useQuery({ queryKey: ["trades"], queryFn: getTrades });
    const picks = useQuery({ queryKey: ["r1-picks"], queryFn: getR1Picks });

    const list = trades.data ?? [];
    const closed = list.filter((t) => calcPnl(t) !== null);
    const totalPnl = closed.reduce((sum, t) => sum + (calcPnl(t) ?? 0), 0);
    const wins = closed.filter((t) => (calcPnl(t) ?? 0) > 0).length;
    const winRate = closed.length ? Math.round((wins / closed.length) * 100) : 0;
    const top = picks.data?.stocks.slice(0, 5) ?? [];

    return (
        <>
            <h1 className="page-title">Dashboard</h1>

            <div className="stats">
                <div className="stat"><p>Total Trades</p><strong>{list.length}</strong></div>
                <div className="stat">
                    <p>Total P&amp;L (closed)</p>
                    <strong className={totalPnl >= 0 ? "profit" : "loss"}>
                        ₹{totalPnl.toLocaleString("en-IN", { minimumFractionDigits: 2 })}
                    </strong>
                </div>
                <div className="stat"><p>Win Rate</p><strong>{winRate}%</strong></div>
                <div className="stat"><p>R1 matches (last session)</p><strong>{picks.data?.matches ?? "-"}</strong></div>
            </div>

            {trades.isError && <p className="error">{getErrorMessage(trades.error)}</p>}

            <div className="card">
                <div className="toolbar">
                    <h2>Top R1 picks</h2>
                    <Link to="/picks" className="link">View all picks</Link>
                </div>

                {picks.isLoading && <p>Loading the latest NSE data...</p>}
                {picks.isError && <p className="error">{getErrorMessage(picks.error)}</p>}
                {picks.data && top.length === 0 && <p className="empty">No picks in the last session.</p>}

                {top.length > 0 && (
                    <div className="table-wrap">
                        <table>
                            <thead>
                                <tr>
                                    <th>Symbol</th><th>Close (₹)</th><th>Change</th>
                                    <th>Entry above</th><th>Stop-loss</th><th>Target 1</th>
                                </tr>
                            </thead>
                            <tbody>
                                {top.map((r) => (
                                    <tr key={r.symbol}>
                                        <td><strong>{r.symbol}</strong></td>
                                        <td>{inr(r.close)}</td>
                                        <td className="profit">{r.percentChange.toFixed(2)}%</td>
                                        <td>{inr(r.entry)}</td>
                                        <td>{inr(r.stopLoss)}</td>
                                        <td>{inr(r.target1)}</td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </div>
                )}
            </div>
        </>
    );
}