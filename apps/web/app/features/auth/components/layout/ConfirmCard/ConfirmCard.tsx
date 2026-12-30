/** The centred card that holds an email confirmation outcome. */
const ConfirmCard = ({ children }: { children: React.ReactNode }) => (
    <div className="flex w-full max-w-[26.25rem] flex-col items-center gap-4 rounded-box bg-base-100 p-[clamp(1rem,5vw,2rem)] text-center shadow-sm">
        {children}
    </div>
);

export default ConfirmCard;
