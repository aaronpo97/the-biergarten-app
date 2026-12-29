import StarRating from '../../../../components/ui/StarRating';

interface YourRatingCardProps {
    value: number;
    onChange: (value: number) => void;
}

const YourRatingCard = ({ value, onChange }: YourRatingCardProps) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body flex-row flex-wrap items-center justify-between gap-3 p-4">
            <div className="flex min-w-0 flex-col gap-1">
                <h2 className="card-title m-0 text-lg leading-tight">Your rating</h2>
                <p className="text-base-content/70 m-0">
                    {value
                        ? `You rated this ${value} of 5. Tap another star to change it.`
                        : 'Tap a star to rate this brewery.'}
                </p>
            </div>
            <StarRating value={value} onChange={onChange} size="xl" />
        </div>
    </div>
);

export default YourRatingCard;
