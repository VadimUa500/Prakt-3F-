module Program

open LibraryDomain

[<EntryPoint>]
let main _ =

    // --- доступні книги ---
    printfn "=== УСІ ДОСТУПНІ КНИЖКИ ==="
    getAvailableBooks libraryCatalog
    |> List.iter (fun b -> printfn "- %s" b.Title)

    // --- книги жанру Programming ---
    printfn "\n=== КНИЖКИ ЖАНРУ PROGRAMMING ==="
    getBooksByGenre Programming libraryCatalog
    |> List.iter (fun b -> printfn "- %s" b.Title)

    // --- книги автора ---
    printfn "\n=== КНИЖКИ АВТОРА George Orwell ==="
    getBooksByAuthor "George Orwell" libraryCatalog
    |> List.iter (fun b -> printfn "- %s" b.Title)

    // --- усі назви ---
    printfn "\n=== УСІ НАЗВИ КНИЖОК ==="
    getTitles libraryCatalog
    |> List.iter (printfn "- %s")

    // --- сторінки ---
    let pages =
        totalPagesByGenre Programming libraryCatalog

    printfn "\n=== ЗАГАЛЬНА КІЛЬКІСТЬ СТОРІНОК (PROGRAMMING) ==="
    printfn "%d сторінок" pages

    // --- середнє ---
    printfn "\n=== СЕРЕДНЯ КІЛЬКІСТЬ СТОРІНОК ==="
    match averagePages libraryCatalog with
    | Some avg -> printfn "%.2f сторінки" avg
    | None -> printfn "Каталог порожній"

    0
