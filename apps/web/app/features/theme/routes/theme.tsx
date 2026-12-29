import ColorTokens from '../components/ColorTokens';
import ComponentSamples from '../components/ComponentSamples';
import ThemeTiles from '../components/ThemeTiles';
import TypeSamples from '../components/TypeSamples';
import type { Route } from './+types/theme';

export const meta = ({}: Route.MetaArgs) => {
    return [
        { title: 'Theme | The Biergarten App' },
        {
            name: 'description',
            content: 'Theme guide and switcher for The Biergarten App',
        },
    ];
};

const ThemePage = () => (
    <main className="flex-1 bg-base-200 px-4 pt-[clamp(1.25rem,4vw,2rem)] pb-[clamp(2.5rem,8vw,4rem)] tablet:px-8 lg:px-5">
        <div className="mx-auto flex w-full max-w-[1112px] flex-col gap-4">
            <div className="flex flex-col gap-2">
                <h1 className="m-0 text-page">Theme guide</h1>
                <p className="m-0 max-w-xl text-base-content/70">
                    Four themes share one set of tokens, so each component is built once. Pick a
                    theme to preview it.
                </p>
            </div>

            <ThemeTiles />
            <ColorTokens />

            <div className="flex flex-wrap items-start gap-4">
                <div className="min-w-0 grow basis-[280px]">
                    <TypeSamples />
                </div>
                <div className="min-w-0 grow-2 basis-[420px] tablet:max-lg:basis-[380px]">
                    <ComponentSamples />
                </div>
            </div>
        </div>
    </main>
);

export default ThemePage;
