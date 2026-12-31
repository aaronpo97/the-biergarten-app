import { useState } from 'react';
import { initials } from '../../../../utils/initials';

interface ProfileAvatarProps {
    avatarUrl: string;
    displayName: string;
}

/**
 * Renders the user's current avatar photo, falling back to their initials when the public
 * profile payload carries an empty `avatarUrl` or the hosted image fails to load.
 */
const ProfileAvatar = ({ avatarUrl, displayName }: ProfileAvatarProps) => {
    const [didImageFail, setDidImageFail] = useState(false);
    const showPhoto = avatarUrl.length > 0 && !didImageFail;

    return (
        <div
            className={`avatar ml-4 size-32 self-start rounded-full ${showPhoto ? '' : 'avatar-placeholder'}`}
        >
            {showPhoto ? (
                <div className="w-full h-full rounded-full overflow-hidden">
                    <img
                        src={avatarUrl}
                        alt={`${displayName}'s avatar`}
                        className="w-full h-full object-cover"
                        onError={() => setDidImageFail(true)}
                    />
                </div>
            ) : (
                <div className="bg-secondary text-secondary-content w-full h-full rounded-full flex items-center justify-center">
                    <span className="text-3xl font-bold">{initials(displayName)}</span>
                </div>
            )}
        </div>
    );
};

export default ProfileAvatar;
