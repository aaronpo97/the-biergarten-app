const AVATAR_COLOURS = ['bg-primary', 'bg-secondary', 'bg-accent', 'bg-neutral', 'bg-info'];

interface AvatarProps {
    initials: string;
    colourIndex?: number;
}

const Avatar = ({ initials, colourIndex }: AvatarProps) => {
    const colourClass =
        colourIndex === undefined
            ? 'bg-secondary text-secondary-content'
            : `${AVATAR_COLOURS[colourIndex % AVATAR_COLOURS.length]} text-white`;

    return (
        <div className="avatar avatar-placeholder shrink-0">
            <div className={`${colourClass} w-9 rounded-full`}>
                <span className="text-sm font-bold">{initials}</span>
            </div>
        </div>
    );
};

export default Avatar;
