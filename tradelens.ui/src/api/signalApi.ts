import axios from "axios";
import type { ScanResult, StockSignal } from "../types/signal";

const api = axios.create({
    baseURL: "http://localhost:5207/api",
    timeout: 90000,   // the first call downloads two NSE files
});

export const getR1Picks = async (): Promise<ScanResult> =>
    (await api.get<ScanResult>("/signals/r1-breakouts")).data;

export const getBreakouts = async (): Promise<StockSignal[]> =>
    (await api.get<StockSignal[]>("/signals/breakouts")).data;

export const analyzeSymbols = async (symbols: string[]): Promise<StockSignal[]> =>
    (await api.post<StockSignal[]>("/signals/analyze", { symbols })).data;