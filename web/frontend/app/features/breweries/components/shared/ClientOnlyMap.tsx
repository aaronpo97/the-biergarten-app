import ClientOnly from '../../../../components/ClientOnly';

interface ClientOnlyMapProps {
    placeholderClassName: string;
    render: () => React.JSX.Element;
}

const ClientOnlyMap = ({ placeholderClassName, render }: ClientOnlyMapProps) => (
    <ClientOnly fallback={<div className={placeholderClassName} />}>{render}</ClientOnly>
);

export default ClientOnlyMap;
