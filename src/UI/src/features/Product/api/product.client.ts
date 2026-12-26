import { createHttpClient } from "../../../utils/httpClient";
import { type Book, type BookDetail, type TableData } from "../type";
import { API_PREFIX } from "../../../constants/apiPrefixes";

export const productClient = createHttpClient(`${import.meta.env.VITE_API_URL}${API_PREFIX.PRODUCT}`);

export const getBooks = async (pageNumber: number, pageSize: number) => {
    const response = await productClient.post<TableData<Book>>("Book/get", {
        pageNumber,
        pageSize,
    });
    return response.data;
};

export const getBookById = async (id: string) => {
    const response = await productClient.get<BookDetail>(`Book/get/${id}`);
    return response.data;
};

export const incrementBookViewCount = async (id: string): Promise<void> => {
    await productClient.post("Book/update-count", JSON.stringify(id), {
        headers: { "Content-Type": "application/json" },
    });
};
