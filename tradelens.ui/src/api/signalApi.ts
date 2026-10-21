import { api } from "./client";
import type { ScanResult, StockSignal } from "../types/signal";

export const getR1Picks = async (): Promise<ScanResult> =>
    (await api.get<ScanResult>("/signals/r1-breakouts")).data;

export const getBreakouts = async (): Promise<StockSignal[]> =>
    (await api.get<StockSignal[]>("/signals/breakouts")).data;

export const analyzeSymbols = async (symbols: string[]): Promise<StockSignal[]> =>
    (await api.post<StockSignal[]>("/signals/analyze", { symbols })).data;