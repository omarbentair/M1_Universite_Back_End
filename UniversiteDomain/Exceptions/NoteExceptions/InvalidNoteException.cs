namespace UniversiteDomain.Exceptions.NoteExceptions;

public class InvalidNoteException(string message) : Exception(message) { }
public class DuplicateNoteException(string message) : Exception(message) { }
public class UeHorsParcoursException(string message) : Exception(message) { }
