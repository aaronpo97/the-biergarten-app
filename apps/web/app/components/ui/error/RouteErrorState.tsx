import { isRouteErrorResponse } from 'react-router';

const RouteErrorState = ({ error }: { error: unknown }) => {
    let title = 'Something went wrong';
    let message = 'An unexpected error occurred.';

    if (isRouteErrorResponse(error)) {
        title = error.status === 503 ? 'Service unavailable' : `Error ${error.status}`;
        message =
            typeof error.data === 'string' && error.data ? error.data : error.statusText || message;
    } else if (import.meta.env.DEV && error instanceof Error) {
        message = error.message;
    }

    return (
        <div className="min-h-[50vh] flex items-center justify-center p-4">
            <div role="alert" className="card w-full max-w-md bg-base-100 shadow">
                <div className="card-body items-center gap-3 text-center">
                    <h1 className="card-title text-subsection">{title}</h1>
                    <p className="m-0 text-base-content/70">{message}</p>
                    <button
                        type="button"
                        className="btn btn-primary btn-sm"
                        onClick={() => window.location.reload()}
                    >
                        Try again
                    </button>
                </div>
            </div>
        </div>
    );
};

export default RouteErrorState;
