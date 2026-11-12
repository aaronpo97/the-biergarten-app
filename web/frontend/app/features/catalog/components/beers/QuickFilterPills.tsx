import { PRESETS, type PresetId } from './presets';

interface QuickFilterPillsProps {
    activePresetIds: Set<PresetId>;
    onTogglePreset: (id: PresetId) => void;
}

const QuickFilterPills = ({ activePresetIds, onTogglePreset }: QuickFilterPillsProps) => (
    <div className="flex flex-wrap items-center gap-2" role="group" aria-label="Quick filters">
        <span className="text-xs font-bold uppercase tracking-wide text-base-content/70 mr-1">
            Quick filters
        </span>
        {(Object.entries(PRESETS) as [PresetId, (typeof PRESETS)[PresetId]][]).map(
            ([id, preset]) => (
                <button
                    key={id}
                    type="button"
                    onClick={() => onTogglePreset(id)}
                    aria-pressed={activePresetIds.has(id)}
                    className={`btn btn-sm rounded-full ${activePresetIds.has(id) ? 'btn-primary' : 'btn-outline'}`}
                >
                    {preset.label}
                </button>
            ),
        )}
    </div>
);

export default QuickFilterPills;
