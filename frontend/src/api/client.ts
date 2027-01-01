// The access token lives ONLY in memory (a variable), never in localStorage,
// so malicious scripts can't read it from storage. A page reload loses it,
// which is fine: the refresh cookie gets us a new one.
let accessToken: string | null = null;

export function setAccessToken(token: string | null) {
    accessToken = token;
}

// Shapes of the JSON the API returns (TypeScript checks we use them correctly).
export type UserInfo = { id: string; email: string; fullName: string; roles: string[] };
export type AuthResponse = { accessToken: string; expiresAt: string; user: UserInfo | null };
export type Me = UserInfo & { balance: number; currency: string };

// An error that carries the HTTP status and per-field messages from ProblemDetails.
export class ApiError extends Error {
    status: number;
    errors?: Record<string, string[]>;
    constructor(status: number, message: string, errors?: Record<string, string[]>) {
        super(message);
        this.status = status;
        this.errors = errors;
    }
}

async function toApiError(res: Response): Promise<ApiError> {
    try {
        const problem = await res.json();
        return new ApiError(res.status, problem.detail ?? problem.title ?? 'Request failed', problem.errors);
    } catch {
        return new ApiError(res.status, res.statusText || 'Request failed');
    }
}

// If several requests get 401 at the same moment, they must share ONE refresh:
// each refresh token works only once (rotation), so a second parallel refresh would fail.
let refreshing: Promise<boolean> | null = null;

export function refreshAccessToken(): Promise<boolean> {
    refreshing ??= (async () => {
        const res = await fetch('/api/auth/refresh', { method: 'POST', credentials: 'include' });
        if (!res.ok) {
            accessToken = null;
            return false;
        }
        const data: AuthResponse = await res.json();
        accessToken = data.accessToken;
        return true;
    })().finally(() => {
        refreshing = null;
    });
    return refreshing;
}

// Every API call goes through here: adds the token, and on 401 refreshes once and retries.
export async function apiFetch<T>(path: string, method = 'GET', body?: unknown): Promise<T> {
    const send = () =>
        fetch(path, {
            method,
            credentials: 'include', // send/receive the refresh cookie
            headers: {
                'Content-Type': 'application/json',
                ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}),
            },
            body: body === undefined ? undefined : JSON.stringify(body),
        });

    let res = await send();

    if (res.status === 401 && !path.startsWith('/api/auth/') && (await refreshAccessToken())) {
        res = await send(); // retry once with the fresh token
    }

    if (!res.ok) throw await toApiError(res);
    if (res.status === 204) return undefined as T;
    return (await res.json()) as T;
}
