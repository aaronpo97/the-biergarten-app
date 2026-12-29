import PanelCard from '../../../../../components/ui/PanelCard';

interface AvailabilityCardProps {
    type: string;
    formats: string[];
}

const AvailabilityCard = ({ type, formats }: AvailabilityCardProps) => (
    <PanelCard title="Availability" aside="Mock data">
        <div className="flex flex-wrap gap-2">
            <span className="badge badge-outline badge-success">{type}</span>
            {formats.map((format) => (
                <span key={format} className="badge border-base-300 bg-base-300">
                    {format}
                </span>
            ))}
        </div>
    </PanelCard>
);

export default AvailabilityCard;
