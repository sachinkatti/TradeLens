export interface StockSignal {
    symbol: string;
    name: string;
    close: number;
    percentChange: number;
    volume: number;
    deliveryPercent: number;
    todayPivot: number;
    todayR1: number;
    closedAboveR1: boolean;
    pivot: number;
    r1: number;
    r2: number;
    s1: number;
    s2: number;
    pattern: string;
    score: number;
    signal: "BUY WATCH" | "WAIT" | "AVOID" | "NO DATA";
    entry: number;
    stopLoss: number;
    target1: number;
    target2: number;
}

export interface ScanResult {
    sessionDate: string;
    previousDate: string;
    scanned: number;
    matches: number;
    stocks: StockSignal[];
}