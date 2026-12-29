import GuideCard from './GuideCard';

const SAMPLES = [
    {
        role: 'Page title',
        font: 'Bricolage 800',
        text: 'Pale ale',
        className: 'font-serif text-[2.5rem] leading-[1.05] font-extrabold tracking-[-0.015em]',
    },
    {
        role: 'Section',
        font: 'Bricolage 800',
        text: 'Trending',
        className: 'font-serif text-[1.875rem] leading-[1.1] font-extrabold',
    },
    {
        role: 'Card title',
        font: 'Bricolage 700',
        text: 'Tasting notes',
        className: 'font-serif text-lg leading-tight font-bold',
    },
    {
        role: 'Body',
        font: 'Public Sans 16',
        text: 'Toasted biscuit and earthy hops.',
        className: 'text-base',
    },
    {
        role: 'Secondary',
        font: 'Public Sans 14',
        text: 'Brewed by Round Grove Brewery',
        className: 'text-sm',
    },
    { role: 'Badge', font: 'Public Sans 13', text: '4.8% ABV, 29 IBU', className: 'text-xs' },
];

const TypeSamples = () => (
    <GuideCard title="Type">
        <ul className="m-0 list-none divide-y divide-base-300 p-0">
            {SAMPLES.map((sample) => (
                <li key={sample.role} className="flex flex-col gap-1 py-3 first:pt-0 last:pb-0">
                    <span className={sample.className}>{sample.text}</span>
                    <span className="flex justify-between gap-2 text-xs text-base-content/70">
                        <span>{sample.role}</span>
                        <span>{sample.font}</span>
                    </span>
                </li>
            ))}
        </ul>
    </GuideCard>
);

export default TypeSamples;
