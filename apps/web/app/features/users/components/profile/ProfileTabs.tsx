import { Tab, TabGroup, TabList, TabPanel, TabPanels } from '@headlessui/react';
import type { ReactNode } from 'react';

export type ProfileTab = 'activity' | 'following' | 'liked';

const TABS: { id: ProfileTab; label: string }[] = [
    { id: 'activity', label: 'Activity' },
    { id: 'following', label: 'Following' },
    { id: 'liked', label: 'Liked' },
];

interface ProfileTabsProps {
    activeTab: ProfileTab;
    onChange: (tab: ProfileTab) => void;
    panels: Record<ProfileTab, ReactNode>;
}

const ProfileTabs = ({ activeTab, onChange, panels }: ProfileTabsProps) => {
    const selectedIndex = TABS.findIndex((tab) => tab.id === activeTab);

    return (
        <TabGroup selectedIndex={selectedIndex} onChange={(index) => onChange(TABS[index].id)}>
            <TabList className="flex flex-wrap justify-center gap-1 rounded-[10px] bg-base-100 p-2">
                {TABS.map((tab) => (
                    <Tab
                        key={tab.id}
                        className="btn flex-1 [--size:2.25rem] not-data-selected:btn-ghost data-selected:btn-primary pointer-coarse:[--size:2.5rem]"
                    >
                        {tab.label}
                    </Tab>
                ))}
            </TabList>
            <TabPanels className="mt-3">
                {TABS.map((tab) => (
                    <TabPanel key={tab.id}>{panels[tab.id]}</TabPanel>
                ))}
            </TabPanels>
        </TabGroup>
    );
};

export default ProfileTabs;
