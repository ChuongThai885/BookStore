import { useQuery, type UseQueryResult } from "@tanstack/react-query";
import { isAxiosError } from "axios";
import { Link, useLocation, useParams } from "react-router-dom";
import { getBookById } from "../../features/Product/api/product.client";
import { type BookDetail } from "../../features/Product/type";

function getBookCoverImage(state: unknown): string {
    return (
        typeof state === "object" &&
        state !== null &&
        "bookCoverImage" in state &&
        typeof state.bookCoverImage === "string"
            ? state.bookCoverImage
            : "/chiikawa1.png"
    );
}

function isBookNotFound(error: unknown): boolean {
    return isAxiosError(error) && error.response?.status === 404;
}

function BookDetailContent({ id, query }: { id: string | undefined; query: UseQueryResult<BookDetail> }) {
    const { data: book, isPending, isError, error } = query;

    if (!id) {
        return <p role="alert" className="text-red-500">A book ID is required.</p>;
    }

    if (isPending) {
        return <p role="status">Loading book details...</p>;
    }

    if (isError) {
        return (
            <p role="alert" className="text-red-500">
                {isBookNotFound(error)
                    ? "Book not found."
                    : "Unable to load book details. Please try again."}
            </p>
        );
    }

    if (!book) {
        return <p role="alert" className="text-red-500">Book not found.</p>;
    }

    return (
        <>
            <h1 className="mb-4 text-2xl font-semibold">{book.title}</h1>
            <dl className="grid grid-cols-[auto_1fr] gap-x-4 gap-y-2">
                <dt>Author:</dt>
                <dd>{book.author?.name}</dd>
                <dt>Genres:</dt>
                <dd>{book.genres.map((genre) => genre.name).join(", ")}</dd>
                <dt>Price:</dt>
                <dd>$ {book.price}</dd>
            </dl>
            {book.description && (
                <div className="mt-6">
                    <h2 className="mb-2 text-lg font-medium">Description</h2>
                    <p className="whitespace-pre-wrap">{book.description}</p>
                </div>
            )}
        </>
    );
}

export default function ProductDetail() {
    const { id } = useParams<{ id: string }>();
    const location = useLocation();
    const bookCoverImage = getBookCoverImage(location.state);

    const query = useQuery({
        queryKey: ["book", id],
        queryFn: () => {
            if (!id) throw new Error("A book ID is required.");
            return getBookById(id);
        },
        enabled: !!id,
        retry: (failureCount, error) =>
            !isBookNotFound(error) && failureCount < 3,
    });

    return (
        <div className="mx-auto max-w-5xl p-4">
            <Link to="/products" className="mb-4 inline-block underline">
                Back to products
            </Link>
            <div className="grid gap-6 rounded bg-white p-4 shadow-md md:grid-cols-2">
                <img
                    src={bookCoverImage}
                    alt={query.data?.title ?? "Book cover"}
                    className="aspect-[3/4] w-full rounded object-cover"
                />
                <div>
                    <BookDetailContent id={id} query={query} />
                </div>
            </div>
        </div>
    );
}