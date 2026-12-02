import { useState } from "react";
import { Link } from "react-router-dom";
import { type Book } from "../../features/Product/type";

function getRandomInt(min: number, max: number): number {
    return Math.floor(Math.random() * (max - min + 1)) + min;
}

export const BookCard = ({ book }: { book: Book }) => {
    const [bookCoverImage] = useState(() => `/chiikawa${getRandomInt(1, 6)}.png`);

    return (
        <Link
            to={`/products/${book.id}`}
            state={{ bookCoverImage }}
            className="block rounded border border-white bg-white p-2 shadow-md"
        >
            <img src={bookCoverImage} alt={book.title} className="mb-2 aspect-[3/4] w-full rounded object-cover" />
            <h2 className="text-lg font-medium">{book.title}</h2>
            <div className="flex justify-between">
                <p className="text-sm">Author: </p>
                <p className="text-sm text-gray-600">{book.authorName}</p>
            </div>
            <div className="flex justify-between">
                <p className="text-sm">Price: </p>
                <p className="text-sm text-gray-600">$ {book.price}</p>
            </div>
        </Link>
    );
};
