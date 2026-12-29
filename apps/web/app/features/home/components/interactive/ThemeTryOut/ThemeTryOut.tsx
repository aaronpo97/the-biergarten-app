import ThemeSegmentedControl from '../../../../theme/components/ThemeSegmentedControl';

const ThemeTryOut = () => (
    <section className="bg-base-100">
        <div className="mx-auto grid max-w-7xl items-center gap-6 px-5 py-12 sm:gap-12 sm:py-16 tablet:max-lg:px-8 grid-cols-[repeat(auto-fit,minmax(min(100%,22rem),1fr))]">
            <div className="flex flex-col gap-3 tablet:items-center tablet:text-center">
                <h2 className="m-0 font-serif text-section">Pick a pour that suits you</h2>
                <p className="m-0 max-w-[32rem] leading-normal text-[var(--color-muted)]">
                    Four themes ship with the app — a light lager, a dark roast stout, a berry
                    cassis and a bright weizen. Try one; this page switches with it.
                </p>
            </div>

            <div className="rounded-box bg-base-100 p-4 shadow-sm ring-1 ring-base-300">
                <div className="mb-4 flex items-center justify-between gap-4">
                    <div>
                        <h3 className="m-0 font-serif text-lg">Set the mood</h3>
                        <p className="m-0 mt-1 text-sm opacity-75">Your theme follows your pour.</p>
                    </div>
                    <span className="badge border-base-300 bg-base-300 shrink-0">4 pours</span>
                </div>
                <ThemeSegmentedControl labels="short" />
            </div>
        </div>
    </section>
);

export default ThemeTryOut;
