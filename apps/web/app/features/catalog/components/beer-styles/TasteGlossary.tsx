import SectionHeading from './SectionHeading';
import { TASTE_GLOSSARY, type GlossaryEntry } from '../../utils/style-taste';

// Beer colours, so they stay the same in every theme.
const SRM_SCALE = 'linear-gradient(to right, #ffe699, #e59500 32%, #893500 62%, #2b0500)';

const GlossaryRow = ({ entry }: { entry: GlossaryEntry }) => (
    <div className="flex flex-wrap gap-x-10 gap-y-4 border-t border-base-content/15 py-7">
        <div className="flex flex-[1_1_13.75rem] flex-col gap-3">
            <h4 className="m-0 font-serif text-2xl leading-tight font-bold">{entry.term}</h4>
            {entry.unit && (
                <p className="m-0 flex flex-col gap-1">
                    <span className="font-serif text-[2rem] leading-none font-extrabold">
                        {entry.unit.code}
                    </span>
                    <span className="text-[0.8125rem] text-base-content/70">{entry.unit.name}</span>
                </p>
            )}
        </div>
        <div className="flex flex-[999_1_min(100%,26.25rem)] flex-col gap-4">
            <p className="m-0 max-w-[62ch] text-[1.0625rem] leading-[1.65]">{entry.definition}</p>
            <div className="flex max-w-[34rem] flex-col gap-1.5">
                {entry.unit?.code === 'SRM' ? (
                    <div
                        aria-hidden="true"
                        className="h-3.5 rounded-full"
                        style={{ background: SRM_SCALE }}
                    />
                ) : (
                    <div aria-hidden="true" className="h-0.5 bg-base-content/35" />
                )}
                <div className="flex justify-between gap-4 text-[0.8125rem] text-base-content/70">
                    <span>{entry.lowLabel}</span>
                    <span className="text-right">{entry.highLabel}</span>
                </div>
            </div>
            <p className="m-0 max-w-[68ch] text-sm leading-relaxed text-base-content/70">
                {entry.note}
            </p>
        </div>
    </div>
);

const GlossaryGroup = ({
    title,
    summary,
    available,
}: {
    title: string;
    summary: string;
    available: boolean;
}) => (
    <div className="card bg-base-100 shadow">
        <div className="card-body gap-0 px-[clamp(1.25rem,3vw,2rem)] py-0 pb-1 text-base">
            <div className="flex flex-wrap items-baseline gap-x-4 gap-y-1 pt-6 pb-4">
                <h3 className="m-0 font-serif text-lg font-bold">{title}</h3>
                <p className="m-0 text-sm text-base-content/70">{summary}</p>
            </div>
            {TASTE_GLOSSARY.filter((entry) => entry.available === available).map((entry) => (
                <GlossaryRow key={entry.term} entry={entry} />
            ))}
        </div>
    </div>
);

const TasteGlossary = () => (
    <section id="taste-glossary" className="scroll-mt-20 flex flex-col gap-4">
        <SectionHeading title="How to read a style">
            Three come with numbers. Two you judge by taste.
        </SectionHeading>

        <GlossaryGroup title="Compare by number" summary="Every style lists these." available />
        <GlossaryGroup
            title="Judge by taste"
            summary="We have no figures for these yet."
            available={false}
        />
    </section>
);

export default TasteGlossary;
