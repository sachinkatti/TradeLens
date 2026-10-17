import { useEffect, useState } from "react";
import { analyzeSymbols, getBreakouts } from "../api/signalApi";
import type { StockSignal } from "../types/signal";

const errorText = (e: unknown, fallback: string) =>
    (e as { response?: { data?: { message?: string } } }).response?.data?.message ?? fallback;

export default function SignalPanel() {
    const [rows, setRows] = useState<StockSignal[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [updated, setUpdated] = useState("");
    const [manual, setManual] = useState("");

    const load = async () => {
        setLoading(true);
        setError("");
        try {
            setRows(await getBreakouts());
            setUpdated(new Date().toLocaleTimeString("en-IN"));
        } catch (e) {
            setError(errorText(e, "Could not load the Chartink list. Is the API running?"));
        } finally {
            setLoading(false);
        }
    };

    const runManual = async () => {
        const symbols = manual.split(/[\s,]+/).filter(Boolean);
        if (symbols.length === 0) return setError("Paste at least one symbol.");
        setLoading(true);
        setError("");
        try {
            setRows(await analyzeSymbols(symbols));
            setUpdated(new Date().toLocaleTimeString("en-IN"));
        } catch (e) {
            setError(errorText(e, "Analysis failed."));
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        load();                       // load the list when the page opens
    }, []);

    const badgeClass = (signal: string) =>
        signal === "BUY WATCH" ? "badge badge-buy"
            : signal === "AVOID" ? "badge badge-sell"
                : "badge badge-wait";

    const inr = (n: number) => (n ? n.toLocaleString("en-IN") : "-");

    return (
        <div className="card">
            <div className="toolbar">
                <h2>Short-term Breakouts</h2>
                <div>
                    {updated && <span className="sub">Updated {updated}</span>}
                    <button className="btn btn-primary" onClick={load} disabled={loading}
                        style={{ marginLeft: 12 }}>
                        {loading ? "Loading..." : "Refresh"}
                    </button>
                </div>
            </div>

            {error && <p className="error">{error}</p>}

            {!loading && !error && rows.length === 0 && (
                <p className="empty">No stocks in the list right now.</p>
            )}

            {rows.length > 0 && (
                <div className="table-wrap">
                    <table>
                        <thead>
                            <tr>
                                <th>Stock</th><th>Close (₹)</th><th>Change</th><th>Volume</th>
                                <th>Signal</th><th>Pattern</th><th>Score</th>
                                <th>Entry</th><th>Stop-loss</th><th>Target 1</th><th>Target 2</th>
                            </tr>
                        </thead>
                        <tbody>
                            {rows.map((r) => (
                                <tr key={r.symbol}>
                                    <td>
                                        <strong>{r.symbol}</strong>
                                        <div className="sub">{r.name}</div>
                                    </td>
                                    <td>{inr(r.close)}</td>
                                    <td className={r.percentChange >= 0 ? "profit" : "loss"}>
                                        {r.close ? `${r.percentChange.toFixed(2)}%` : "-"}
                                    </td>
                                    <td>{inr(r.volume)}</td>
                                    <td><span className={badgeClass(r.signal)}>{r.signal}</span></td>
                                    <td>{r.pattern}</td>
                                    <td>{r.signal === "NO DATA" ? "-" : r.score}</td>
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

            <details style={{ marginTop: 16 }}>
                <summary>Chartink not loading? Paste symbols manually</summary>
                <div className="field" style={{ marginTop: 8 }}>
                    <textarea rows={2} value={manual} placeholder="TECHM, OAL, SKYGOLD"
                        onChange={(e) => setManual(e.target.value)} />
                </div>
                <button className="btn btn-primary" style={{ marginTop: 8 }}
                    onClick={runManual} disabled={loading}>Analyze</button>
            </details>
        </div>
    );
}