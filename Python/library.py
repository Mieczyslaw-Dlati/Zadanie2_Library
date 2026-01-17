from datetime import datetime

class Book:
    def __init__(self, book_id, title, author):
        self.book_id = book_id
        self.title = title
        self.author = author
        self.is_available = True

    def __str__(self):
        status = "Dostępna" if self.is_available else "Wypożyczona"
        return f"[{self.book_id}] '{self.title}' - {self.author} ({status})"

class Member:
    def __init__(self, member_id, name):
        self.member_id = member_id
        self.name = name

    def __str__(self):
        return f"Użytkownik: {self.name} (ID: {self.member_id})"

class Loan:
    def __init__(self, book, member):
        self.book = book
        self.member = member
        self.loan_date = datetime.now()
        self.return_date = None

    def end_loan(self):
        self.return_date = datetime.now()
        self.book.is_available = True

class Library:
    def __init__(self):
        self.books = []
        self.members = []
        self.loans = []

    def add_book(self, book):
        self.books.append(book)

    def register_member(self, member):
        self.members.append(member)

    def borrow_book(self, book_id, member_id):
        book = next((b for b in self.books if b.book_id == book_id), None)
        member = next((m for m in self.members if m.member_id == member_id), None)

        if book and member:
            if book.is_available:
                book.is_available = False
                loan = Loan(book, member)
                self.loans.append(loan)
                print(f"Sukces: {member.name} wypożyczył '{book.title}'.")
            else:
                print(f"Błąd: Książka '{book.title}' jest już wypożyczona.")
        else:
            print("Błąd: Nieprawidłowe ID książki lub użytkownika.")

    def return_book(self, book_id):
        loan = next((l for l in self.loans if l.book.book_id == book_id and l.return_date is None), None)
        
        if loan:
            loan.end_loan()
            print(f"Sukces: Zwrócono książkę '{loan.book.title}'.")
        else:
            print("Błąd: Ta książka nie jest obecnie wypożyczona.")

    def show_inventory(self):
        print("\n--- Stan Biblioteki ---")
        for book in self.books:
            print(book)
        print("-----------------------")

if __name__ == "__main__":
    lib = Library()

    lib.add_book(Book(1, "Wiedźmin: Ostatnie Życzenie", "A. Sapkowski"))
    lib.add_book(Book(2, "Czysty Kod", "R. C. Martin"))
    lib.add_book(Book(3, "Diuna", "F. Herbert"))

    lib.register_member(Member(101, "Jan Kowalski"))
    lib.register_member(Member(102, "Anna Nowak"))

    lib.show_inventory()

    lib.borrow_book(1, 101)
    lib.borrow_book(2, 102)
    lib.borrow_book(1, 102)

    lib.show_inventory()

    lib.return_book(1)

    lib.show_inventory()