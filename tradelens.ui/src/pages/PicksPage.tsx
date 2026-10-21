import R1Panel from "../components/R1Panel";
import SignalPanel from "../components/SignalPanel";

export default function PicksPage() {
    return (
        <>
            <h1 className="page-title">Picks</h1>
            <R1Panel />
            <SignalPanel />
        </>
    );
}