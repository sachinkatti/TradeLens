import { useQuery } from "@tanstack/react-query";
import { getErrorMessage } from "../api/client";
import { getR1Picks } from "../api/signalApi";

const fmtDate = (d: string) =>
    new Date(d + "T00:00:00").toLocaleDateString("en-IN", { day: "2-digit", month: "short", year: "numeric" });

const inr = (n: number) => n.toLocaleString("en-IN");

export default function R1Panel() {
    const { data, isLoading, isFetching, isError, error, refetch } = useQuery({
        queryKey: ["r1-picks"],
        queryFn: getR1Picks,
    });

    return (
        <div className="card">
            <div className="toolbar">
                <div>
                    <h2>R1 Breakout Picks</h2>
                    {data && (
                        <span className="sub">
                            Session {fmtDate(data.sessionDate)} (levels from {fmtDate(data.previousDate)}) ·
                            Scanned {data.scanned} · Matches {data.matches}
                        </span>
                    )}
                </div>
                <button className="btn btn-primary" onClick={() => refetch()} disabled={isFetching}>
                    {isFetching ? "Loading..." : "Refresh"}
                </button>
            </div>

            {isLoading && <p>Loading the latest NSE data...</p>}
            {isError && <p className="error">{getErrorMessage(error)}</p>}

            {data && data.stocks.length === 0 && (
                <p className="empty">No stock closed above R1 with a strong green candle in this session.</p>
            )}

            {data && data.stocks.length > 0 && (
                <div className="table-wrap">
                    <table>
                        <thead>
                            <tr>
                                <th>Symbol</th><th>Close (₹)</th><th>Change</th><th>Volume</th>
                                <th>Delivery %</th><th>R1 (today)</th><th>Score</th>
                                <th>Entry above</th><th>Stop-loss</th><th>Target 1</th><th>Target 2</th>
                            </tr>
                        </thead>
                        <tbody>
                            {data.stocks.map((r) => (
                                <tr key={r.symbol}>
                                    <td>
                                        <strong>{r.symbol}</strong>
                                        <div className="sub">{r.pattern !== "None" ? r.pattern : ""}</div>
                                    </td>
                                    <td>{inr(r.close)}</td>
                                    <td className="profit">{r.percentChange.toFixed(2)}%</td>
                                    <td>{inr(r.volume)}</td>
                                    <td>{r.deliveryPercent ? `${r.deliveryPercent.toFixed(1)}%` : "-"}</td>
                                    <td>{inr(r.todayR1)}</td>
                                    <td>{r.score}</td>
                                    <td>{inr(r.entry)}</td>
                                    <td>{inr(r.stopLoss)}</td>
                                    <td>{inr(r.target1)}</td>
                                    <td>{inr(r.target2)}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            )}

            <p className="note">
                {/* Screener output, not investment advice. Before acting, check in your broker app that the stock
                is not stuck at a circuit limit and that there is no news or result due. Enter only if the price
                trades above the entry level, and always place the stop-loss. */}
            </p>
        </div>
    );
}