import { useState } from "react";
import { createTrade } from "../api/tradeApi";

interface Props {
    onAdded: () => void;
}

export default function TradeForm({ onAdded }: Props) {
    const [symbol, setSymbol] = useState("");
    const [side, setSide] = useState<"BUY" | "SELL">("BUY");
    const [quantity, setQuantity] = useState("");
    const [entryPrice, setEntryPrice] = useState("");
    const [exitPrice, setExitPrice] = useState("");
    const [tradeDate, setTradeDate] = useState("");
    const [error, setError] = useState("");

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError("");

        if (Number(quantity) < 1) return setError("Quantity must be at least 1.");
        if (Number(entryPrice) <= 0) return setError("Entry price must be greater than 0.");

        try {
            await createTrade({
                symbol,
                side,
                quantity: Number(quantity),
                entryPrice: Number(entryPrice),
                exitPrice: exitPrice === "" ? null : Number(exitPrice),
                tradeDate,
            });
            setSymbol("");
            setQuantity("");
            setEntryPrice("");
            setExitPrice("");
            onAdded();
        } catch {
            setError("Could not save the trade. Check the values and try again.");
        }
    };

    return (
        <form onSubmit={handleSubmit} className="form">
            <div className="field">
                <label htmlFor="symbol">Symbol</label>
                <input id="symbol" placeholder="e.g. RELIANCE" value={symbol} required
                    onChange={(e) => setSymbol(e.target.value)} />
            </div>

            <div className="field">
                <label htmlFor="side">Side</label>
                <select id="side" value={side}
                    onChange={(e) => setSide(e.target.value as "BUY" | "SELL")}>
                    <option>BUY</option>
                    <option>SELL</option>
                </select>
            </div>

            <div className="field">
                <label htmlFor="quantity">Quantity</label>
                <input id="quantity" type="number" min={1} placeholder="e.g. 10" value={quantity}
                    required onChange={(e) => setQuantity(e.target.value)} />
            </div>

            <div className="field">
                <label htmlFor="entry">Entry Price (₹)</label>
                <input id="entry" type="number" step="0.01" placeholder="e.g. 2900" value={entryPrice}
                    required onChange={(e) => setEntryPrice(e.target.value)} />
            </div>

            <div className="field">
                <label htmlFor="exit">Exit Price (₹, optional)</label>
                <input id="exit" type="number" step="0.01" placeholder="Leave empty if open" value={exitPrice}
                    onChange={(e) => setExitPrice(e.target.value)} />
            </div>

            <div className="field">
                <label htmlFor="date">Trade Date</label>
                <input id="date" type="date" value={tradeDate} required
                    onChange={(e) => setTradeDate(e.target.value)} />
            </div>

            {error && <p className="error">{error}</p>}

            <div className="form-actions">
                <button type="submit" className="btn btn-primary">Add Trade</button>
            </div>
        </form>
    );
}