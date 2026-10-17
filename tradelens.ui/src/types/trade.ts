export interface Trade {
    tradeId: number;
    symbol: string;
    side: "BUY" | "SELL";
    quantity: number;
    entryPrice: number;
    exitPrice: number | null;
    tradeDate: string;
}