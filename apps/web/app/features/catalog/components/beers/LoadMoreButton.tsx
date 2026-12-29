interface LoadMoreButtonProps {
    loading: boolean;
    onLoadMore: () => void;
}

/**
 * Loads the next page of beers. While it loads, the button uses `aria-disabled` rather than
 * `disabled`, so it keeps keyboard focus.
 */
const LoadMoreButton = ({ loading, onLoadMore }: LoadMoreButtonProps) => (
    <button
        type="button"
        onClick={() => {
            if (!loading) onLoadMore();
        }}
        aria-disabled={loading}
        className={`btn btn-outline btn-primary btn-sm min-w-36 self-center [--size:2.25rem] ${loading ? 'btn-disabled' : ''}`}
    >
        {loading && <span className="loading loading-spinner loading-xs" aria-hidden="true" />}
        {loading ? 'Loading…' : 'Load more'}
    </button>
);

export default LoadMoreButton;
