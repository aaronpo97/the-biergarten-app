import barBackground from '../../../../../assets/beer-flight-background.jpg';

interface AuthSplitLayoutProps {
    headline: string;
    blurb: string;
    children: React.ReactNode;
}

const AuthSplitLayout = ({ headline, blurb, children }: AuthSplitLayoutProps) => (
    <div className="relative flex flex-1 bg-base-200">
        <div
            className="absolute inset-0 bg-base-300 bg-cover bg-center"
            style={{ backgroundImage: `url(${barBackground})` }}
        />

        {/* Darkens the photo from the bottom up so the white hero text stays legible */}
        <div className="pointer-events-none absolute inset-0 bg-[linear-gradient(90deg,#000000cc_0%,#00000066_55%,#00000033_100%),linear-gradient(0deg,#000000b3_30%,#ffffff22_100%)]" />

        <div className="relative mx-auto grid w-full max-w-7xl grid-cols-1 gap-6 split:content-center split:items-center split:gap-10 split:grid-cols-[minmax(0,6fr)_minmax(0,5fr)]">
            <section className="hidden flex-col justify-center gap-4 px-5 pt-8 pb-2 text-white split:flex split:py-14 split:pr-0 split:pl-10">
                <h2 className="text-hero text-balance [text-shadow:0_2px_24px_#0006]">
                    {headline}
                </h2>

                <p className="max-w-[27.5rem] text-base leading-[1.5] split:text-[1.1875rem]">
                    {blurb}
                </p>
            </section>

            <main className="flex items-center justify-center px-4 pt-4 pb-7 split:px-10 split:py-10">
                <div className="flex w-full max-w-[27.5rem] flex-col gap-4 rounded-box bg-base-100 px-5 py-6 shadow-[0_20px_50px_#0005] split:p-8">
                    {children}
                </div>
            </main>
        </div>
    </div>
);

export default AuthSplitLayout;
