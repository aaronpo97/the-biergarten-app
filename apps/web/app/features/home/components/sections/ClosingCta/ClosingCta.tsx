import { Link } from 'react-router';

const ClosingCta = () => (
    <section className="bg-neutral text-neutral-content">
        <div className="mx-auto flex max-w-3xl flex-col items-center gap-4 px-5 py-12 text-center sm:py-16 tablet:max-lg:px-8">
            <h2 className="m-0 font-serif text-section text-balance">
                Your next favourite brewery is on the list.
            </h2>

            <p className="m-0 leading-normal">
                Create an account to save breweries and log the beers you try.
            </p>

            <div className="flex w-full justify-center max-tablet:join tablet:gap-3">
                <Link
                    to="/register"
                    className="btn btn-primary max-tablet:join-item max-tablet:min-h-11 max-tablet:flex-1"
                >
                    Create an account
                </Link>
                <Link
                    to="/login"
                    className="btn btn-outline border-neutral-content text-neutral-content hover:bg-neutral-content hover:text-neutral max-tablet:join-item max-tablet:min-h-11 max-tablet:flex-1"
                >
                    Sign in
                </Link>
            </div>
        </div>
    </section>
);

export default ClosingCta;
