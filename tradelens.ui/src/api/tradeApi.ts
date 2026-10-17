import axios from "axios";
import type { Trade } from "../types/trade";

const api = axios.create({
    baseURL: "http://localhost:5207/api",
});

export const getTrades = async (): Promise<Trade[]> =>
    (await api.get<Trade[]>("/trades")).data;

export const createTrade = async (trade: Omit<Trade, "tradeId">): Promise<Trade> =>
    (await api.post<Trade>("/trades", trade)).data;

export const deleteTrade = async (tradeId: number): Promise<void> => {
    await api.delete(`/trades/${tradeId}`);
};