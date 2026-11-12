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
                <span key={format} className="badge badge-soft">
                    {format}
                </span>
            ))}
        </div>
    </PanelCard>
);

export default AvailabilityCard;
