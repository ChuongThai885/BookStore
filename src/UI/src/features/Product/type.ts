export interface Genre {
    id: string;
    name: string;
}

export interface Author {
    id: string;
    name: string;
}

export interface Book {
    id: string;
    title: string;
    description: string | null;
    authorName: string;
    price: number;
    inventory: number;
}

export interface BookDetail {
    id: string;
    title: string;
    description: string | null;
    author: Author;
    genres: Genre[];
    price: number;
    inventory: number;
    viewCount: number;
}

export interface TableData<T> {
    data: T[];
    total: number;
    currentPage: number;
    totalPages: number;
    pageSize: number;
    hasNextPage: boolean;
    hasPreviousPage: boolean;
}
