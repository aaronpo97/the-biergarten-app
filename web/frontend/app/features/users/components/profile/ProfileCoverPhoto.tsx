import { useState } from 'react';

interface ProfileCoverPhotoProps {
    coverPhotoUrl: string;
    displayName: string;
}

/**
 * Renders the user's current cover photo across the top of the public profile, falling back to a
 * plain band when the public profile payload carries an empty `coverPhotoUrl` or the hosted image
 * fails to load.
 */
const ProfileCoverPhoto = ({ coverPhotoUrl, displayName }: ProfileCoverPhotoProps) => {
    const [didImageFail, setDidImageFail] = useState(false);
    const showPhoto = coverPhotoUrl.length > 0 && !didImageFail;

    return (
        <div className="rounded-box h-28 sm:h-[190px] bg-base-300 overflow-hidden">
            {showPhoto && (
                <img
                    src={coverPhotoUrl}
                    alt={`${displayName}'s cover photo`}
                    className="w-full h-full object-cover"
                    onError={() => setDidImageFail(true)}
                />
            )}
        </div>
    );
};

export default ProfileCoverPhoto;
