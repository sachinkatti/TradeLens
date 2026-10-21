import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { getErrorMessage } from "../api/client";
import { deleteTrade, getTrades } from "../api/tradeApi";
import TradeForm from "../components/TradeForm";
import TradeTable from "../components/TradeTable";

export default function TradesPage() {
    const queryClient = useQueryClient();

    const { data, isLoading, isError, error } = useQuery({
        queryKey: ["trades"],
        queryFn: getTrades,
    });

    const reload = () => queryClient.invalidateQueries({ queryKey: ["trades"] });

    const remove = useMutation({
        mutationFn: deleteTrade,
        onSuccess: reload,
    });

    return (
        <>
            <h1 className="page-title">Trades</h1>

            <div className="card">
                <h2>Add Trade</h2>
                <TradeForm onAdded={reload} />
            </div>

            <div className="card">
                <h2>Your Trades</h2>
                {isLoading && <p>Loading...</p>}
                {isError && <p className="error">{getErrorMessage(error)}</p>}
                {remove.isError && <p className="error">{getErrorMessage(remove.error)}</p>}
                {data && <TradeTable trades={data} onDelete={(id) => remove.mutate(id)} />}
            </div>
        </>
    );
}