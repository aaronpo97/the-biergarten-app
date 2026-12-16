// Each background is paired with its -content token, which every theme sets to pass 4.5:1.
export const AVATAR_COLOURS = [
    'bg-primary text-primary-content',
    'bg-secondary text-secondary-content',
    'bg-accent text-accent-content',
    'bg-neutral text-neutral-content',
    'bg-info text-info-content',
];

interface AvatarProps {
    initials: string;
    colourIndex?: number;
}

const Avatar = ({ initials, colourIndex }: AvatarProps) => {
    const colourClass =
        colourIndex === undefined
            ? 'bg-secondary text-secondary-content'
            : AVATAR_COLOURS[colourIndex % AVATAR_COLOURS.length];

    return (
        <div className="avatar avatar-placeholder shrink-0">
            <div className={`${colourClass} w-9 rounded-full`}>
                <span className="text-sm font-bold">{initials}</span>
            </div>
        </div>
    );
};

export default Avatar;
