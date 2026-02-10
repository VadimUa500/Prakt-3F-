module LibraryDomain

// ===== 1. Алгебраїчні типи =====

// Жанр книги (сума типів)
type Genre =
    | Fiction
    | NonFiction
    | Scientific
    | Historical
    | Programming
    | Other

// Статус книги
type BookStatus =
    | Available
    | Issued
    | Archived

// Тип "Книга" (добуток типів)
type Book = {
    Id: int
    Title: string
    Author: string
    Year: int
    Genre: Genre
    Pages: int
    Status: BookStatus
}

// ===== 2. Тестовий каталог =====

let libraryCatalog : Book list = [
    { Id = 1; Title = "Кобзар"; Author = "Тарас Шевченко"; Year = 1840; Genre = Fiction; Pages = 320; Status = Available }
    { Id = 2; Title = "Мистецтво програмування"; Author = "Donald Knuth"; Year = 1968; Genre = Programming; Pages = 650; Status = Issued }
    { Id = 3; Title = "Чистий код"; Author = "Robert C. Martin"; Year = 2008; Genre = Programming; Pages = 450; Status = Available }
    { Id = 4; Title = "1984"; Author = "George Orwell"; Year = 1949; Genre = Fiction; Pages = 328; Status = Available }
    { Id = 5; Title = "Sapiens"; Author = "Yuval Noah Harari"; Year = 2011; Genre = NonFiction; Pages = 512; Status = Issued }
    { Id = 6; Title = "Домашнє кондитерство"; Author = "Умовний автор"; Year = 2015; Genre = NonFiction; Pages = 220; Status = Available }
    { Id = 7; Title = "Історія України"; Author = "Умовний автор"; Year = 2003; Genre = Historical; Pages = 300; Status = Archived }
    { Id = 8; Title = "Алгоритми. Побудова та аналіз"; Author = "Cormen et al."; Year = 1990; Genre = Programming; Pages = 1312; Status = Available }
]

// ===== 3. Фільтрація та пошук =====

// Усі доступні книги
let getAvailableBooks (books: Book list) =
    books |> List.filter (fun b -> b.Status = Available)

// Пошук за жанром
let getBooksByGenre (genre: Genre) (books: Book list) =
    books |> List.filter (fun b -> b.Genre = genre)

// Пошук за автором (нечутливий до регістру)
let getBooksByAuthor (author: string) (books: Book list) =
    books
    |> List.filter (fun b ->
        b.Author.ToLower() = author.ToLower()
    )

// ===== 4. Трансформації та агрегація =====

// Список назв книг
let getTitles (books: Book list) =
    books |> List.map (fun b -> b.Title)

// Загальна кількість сторінок за жанром
let totalPagesByGenre (genre: Genre) (books: Book list) =
    books
    |> List.filter (fun b -> b.Genre = genre)
    |> List.sumBy (fun b -> b.Pages)

// Середня кількість сторінок (Option)
let averagePages (books: Book list) =
    match books with
    | [] -> None
    | _ ->
        let total = books |> List.sumBy (fun b -> b.Pages)
        Some (float total / float books.Length)
