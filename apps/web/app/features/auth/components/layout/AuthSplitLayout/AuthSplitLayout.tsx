import barBackground from '../../../../../assets/beer-flight-background.jpg';

interface AuthSplitLayoutProps {
    headline: string;
    blurb: string;
    children: React.ReactNode;
}

/* A flat scrim keeps the white hero text legible over the photo in every theme. */
const scrim = 'linear-gradient(rgb(20 10 4 / 0.72), rgb(20 10 4 / 0.72))';

const AuthSplitLayout = ({ headline, blurb, children }: AuthSplitLayoutProps) => (
    <main
        className="flex flex-1 items-center justify-center bg-neutral bg-cover bg-center px-5 py-[clamp(1.5rem,4vw,3rem)] tablet:max-lg:px-8"
        style={{ backgroundImage: `${scrim}, url(${barBackground})` }}
    >
        <div className="flex w-full max-w-[72rem] flex-wrap items-center gap-[clamp(1.5rem,5vw,4rem)]">
            {/* The large grow factor leaves the card at its basis while both share a row. */}
            <section className="flex min-w-0 flex-[999_1_min(100%,23.75rem)] flex-col gap-2">
                <h1 className="text-hero text-white">{headline}</h1>
                <p className="max-w-[26.25rem] text-lg text-white/90">{blurb}</p>
            </section>

            <div className="flex min-w-0 flex-[1_1_26.25rem] flex-col gap-2 rounded-box bg-base-100 p-4 shadow-sm">
                {children}
            </div>
        </div>
    </main>
);

export default AuthSplitLayout;
