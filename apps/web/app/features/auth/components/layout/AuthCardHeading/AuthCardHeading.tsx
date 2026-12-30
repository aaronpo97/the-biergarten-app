interface AuthCardHeadingProps {
    title: string;
    subtitle: string;
}

const AuthCardHeading = ({ title, subtitle }: AuthCardHeadingProps) => (
    <div className="flex flex-col gap-2">
        <h2 className="text-lg">{title}</h2>
        <p className="text-base-content/70">{subtitle}</p>
    </div>
);

export default AuthCardHeading;
