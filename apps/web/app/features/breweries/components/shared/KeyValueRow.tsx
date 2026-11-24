interface KeyValueRowProps {
    label: string;
    value: string | number;
}

const KeyValueRow = ({ label, value }: KeyValueRowProps) => (
    <div className="flex items-center justify-between gap-2 text-sm">
        <span className="text-base-content/70">{label}</span>
        <span className="font-semibold tabular-nums">{value}</span>
    </div>
);

export default KeyValueRow;
