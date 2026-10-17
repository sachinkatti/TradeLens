import type { Trade } from "../types/trade";

interface Props {
    trades: Trade[];
    onDelete: (tradeId: number) => void;
}

export const calcPnl = (t: Trade): number | null =>
    t.exitPrice === null
        ? null
        : (t.side === "BUY" ? t.exitPrice - t.entryPrice : t.entryPrice - t.exitPrice) * t.quantity;

export default function TradeTable({ trades, onDelete }: Props) {
    if (trades.length === 0)
        return <p className="empty">No trades yet. Add your first trade above.</p>;

    return (
        <div className="table-wrap">
            <table>
                <thead>
                    <tr>
                        <th>Symbol</th><th>Side</th><th>Qty</th><th>Entry (₹)</th>
                        <th>Exit (₹)</th><th>P&amp;L (₹)</th><th>Date</th><th></th>
                    </tr>
                </thead>
                <tbody>
                    {trades.map((t) => {
                        const pnl = calcPnl(t);
                        return (
                            <tr key={t.tradeId}>
                                <td><strong>{t.symbol}</strong></td>
                                <td>
                                    <span className={`badge ${t.side === "BUY" ? "badge-buy" : "badge-sell"}`}>
                                        {t.side}
                                    </span>
                                </td>
                                <td>{t.quantity}</td>
                                <td>{t.entryPrice.toLocaleString("en-IN")}</td>
                                <td>{t.exitPrice?.toLocaleString("en-IN") ?? "-"}</td>
                                <td className={pnl === null ? "open" : pnl >= 0 ? "profit" : "loss"}>
                                    {pnl === null ? "Open" : pnl.toLocaleString("en-IN", { minimumFractionDigits: 2 })}
                                </td>
                                <td>{new Date(t.tradeDate).toLocaleDateString("en-IN")}</td>
                                <td>
                                    <button className="btn btn-danger" onClick={() => onDelete(t.tradeId)}>Delete</button>
                                </td>
                            </tr>
                        );
                    })}
                </tbody>
            </table>
        </div>
    );
}