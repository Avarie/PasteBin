// Light/dark theme. Loaded as a blocking script in <head> on every page, so the theme is set before the
// page is drawn (no flash of the wrong colours).
//
// - A saved paste: the server renders <html data-theme="..."> with the theme it was written in; that wins.
// - Otherwise: the visitor's last choice with the toggle (localStorage), else light.
//   The operating system's light/dark setting is deliberately not used: only the switcher decides.
// - The toggle button switches the page and remembers the choice for next time.

type Theme = 'light' | 'dark';

const STORAGE_KEY = 'pastebin-theme';
const root = document.documentElement;

function storedTheme(): Theme | null {
    try {
        const value = localStorage.getItem(STORAGE_KEY);
        return value === 'light' || value === 'dark' ? value : null;
    } catch {
        return null; // storage blocked (e.g. some private modes)
    }
}

function preferredTheme(): Theme {
    return storedTheme() ?? 'light';
}

function currentTheme(): Theme {
    return root.dataset.theme === 'dark' ? 'dark' : 'light';
}

function labelToggles(): void {
    const label = currentTheme() === 'dark' ? 'Switch to light theme' : 'Switch to dark theme';
    document.querySelectorAll<HTMLButtonElement>('[data-theme-toggle]').forEach((button) => {
        button.title = label;
        button.setAttribute('aria-label', label);
    });
}

if (!root.dataset.theme) {
    root.dataset.theme = preferredTheme();
}

document.addEventListener('DOMContentLoaded', () => {
    labelToggles();
    document.querySelectorAll<HTMLButtonElement>('[data-theme-toggle]').forEach((button) => {
        button.addEventListener('click', () => {
            const next: Theme = currentTheme() === 'dark' ? 'light' : 'dark';
            root.dataset.theme = next;
            try {
                localStorage.setItem(STORAGE_KEY, next);
            } catch {
                // not remembered, but the page still switches
            }
            labelToggles();
        });
    });
});
