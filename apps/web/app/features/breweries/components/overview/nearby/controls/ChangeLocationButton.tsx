interface ChangeLocationButtonProps {
    onClick: () => void;
}

const ChangeLocationButton = ({ onClick }: ChangeLocationButtonProps) => {
    return (
        <div>
            <button type="button" onClick={onClick} className="btn btn-sm control-compact">
                Change location
            </button>
        </div>
    );
};

export default ChangeLocationButton;
