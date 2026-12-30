import SectionHeading from './SectionHeading';
import { TASTE_GLOSSARY } from '../../utils/style-taste';

const TasteGlossary = () => (
    <section id="taste-glossary" className="scroll-mt-20 flex flex-col gap-4">
        <SectionHeading title="What the words mean">
            And which of them the catalogue can measure
        </SectionHeading>

        <dl className="m-0 grid gap-4 md:grid-cols-2 xl:grid-cols-3">
            {TASTE_GLOSSARY.map((entry) => (
                <div key={entry.term} className="card bg-base-100 shadow">
                    <div className="card-body gap-2 p-4 sm:p-5">
                        <dt className="flex flex-wrap items-baseline gap-2 font-serif text-lg font-semibold">
                            {entry.term}
                            {!entry.available && (
                                <span className="badge border-base-300 bg-base-300 badge-sm font-sans">
                                    Not measured yet
                                </span>
                            )}
                        </dt>
                        <dd className="m-0 flex flex-col gap-2">
                            <p className="m-0 text-sm leading-6 text-base-content/70">
                                {entry.definition}
                            </p>
                            <p className="m-0 text-sm leading-6 text-base-content/70">
                                <span className="font-semibold text-base-content">
                                    How it is measured.
                                </span>{' '}
                                {entry.measuredBy}
                            </p>
                        </dd>
                    </div>
                </div>
            ))}
        </dl>
    </section>
);

export default TasteGlossary;
