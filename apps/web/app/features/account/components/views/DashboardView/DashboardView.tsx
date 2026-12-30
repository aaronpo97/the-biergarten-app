import AuthFlowDemoCard from '../../dashboard/AuthFlowDemoCard/AuthFlowDemoCard';
import SessionInfoCard from '../../dashboard/SessionInfoCard/SessionInfoCard';

interface DashboardViewProps {
    username: string;
    userAccountId: string;
}

const DashboardView = ({ username, userAccountId }: DashboardViewProps) => (
    <div className="flex-1 bg-base-200 px-[clamp(16px,2.6vw,20px)] pt-[clamp(20px,4vw,32px)] pb-[clamp(40px,8vw,64px)] tablet:max-lg:px-8">
        <div className="mx-auto flex max-w-[1232px] flex-col gap-4">
            <SessionInfoCard username={username} userAccountId={userAccountId} />
            <AuthFlowDemoCard />
        </div>
    </div>
);

export default DashboardView;
