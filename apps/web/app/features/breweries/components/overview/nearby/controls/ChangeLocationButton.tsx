interface ChangeLocationButtonProps {
    onClick: () => void;
}

const ChangeLocationButton = ({ onClick }: ChangeLocationButtonProps) => {
    return (
        <div>
            <button type="button" onClick={onClick} className="btn btn-sm min-h-9">
                Change location
            </button>
        </div>
    );
};

export default ChangeLocationButton;
