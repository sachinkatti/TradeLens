import { useEffect, useState } from "react";

type Theme = "light" | "dark";

const readTheme = (): Theme => {
    try {
        const saved = localStorage.getItem("theme");
        if (saved === "light" || saved === "dark") return saved;
    } catch {
        /* storage not available */
    }
    return window.matchMedia?.("(prefers-color-scheme: dark)").matches ? "dark" : "light";
};

export function useTheme() {
    const [theme, setTheme] = useState<Theme>(readTheme);

    useEffect(() => {
        document.documentElement.dataset.theme = theme;   // CSS reads this attribute
        try {
            localStorage.setItem("theme", theme);
        } catch {
            /* ignore */
        }
    }, [theme]);

    const toggle = () => setTheme((t) => (t === "light" ? "dark" : "light"));
    return { theme, toggle };
}