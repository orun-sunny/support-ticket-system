namespace SupportTicket.Domain.Enums;

public enum UserRole { Customer = 1, SupportAgent, Admin }
public enum TicketStatus { Open = 1, InProgress, Resolved, Closed }
public enum TicketPriority { Low = 1, Medium, High }
public enum CloseReason { Completed = 1, CancelledByCustomer }
public enum AssignmentStatus { Pending = 1, Accepted, Rejected, Reassigned, Completed, Cancelled }
public enum NotificationType { StatusChanged = 1, AgentReplied, TicketAssigned }
public enum TicketChangeType { Created = 1, StatusChanged, PriorityChanged, AssignmentChanged }
