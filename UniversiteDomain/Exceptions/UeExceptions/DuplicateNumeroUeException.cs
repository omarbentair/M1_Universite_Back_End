namespace UniversiteDomain.Exceptions.UeExceptions;

public class DuplicateNumeroUeException(string message) : Exception(message) { }
public class InvalidIntituleUeException(string message) : Exception(message) { }
public class UeIntrouvableException(string message) : Exception(message) { }
public class UeDejaEnseigneeException(string message) : Exception(message) { }
