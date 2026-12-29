interface KeyValueRowProps {
    label: string;
    value: string | number;
}

const KeyValueRow = ({ label, value }: KeyValueRowProps) => (
    <div className="flex flex-wrap items-center justify-between gap-2 border-b border-base-300 py-2 text-sm last:border-b-0 last:pb-0">
        <span className="text-base-content/70">{label}</span>
        <span className="font-semibold tabular-nums">{value}</span>
    </div>
);

export default KeyValueRow;
