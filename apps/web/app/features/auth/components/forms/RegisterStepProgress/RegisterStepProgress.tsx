interface RegisterStepProgressProps {
    step: number;
    totalSteps: number;
    name: string;
}

const RegisterStepProgress = ({ step, totalSteps, name }: RegisterStepProgressProps) => (
    <div className="flex flex-col gap-2">
        <div className="flex gap-2" aria-hidden="true">
            {Array.from({ length: totalSteps }, (_, index) => (
                <div
                    key={index}
                    className={`h-1.5 flex-1 rounded-full ${index < step ? 'bg-primary' : 'bg-base-300'}`}
                />
            ))}
        </div>

        <p className="text-xs text-base-content/70">
            Step {step} of {totalSteps}: {name}
        </p>
    </div>
);

export default RegisterStepProgress;
