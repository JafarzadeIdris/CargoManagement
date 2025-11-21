namespace CargoManagement.Application.Features.Package.CreatePackage
{
    public record CreatePackageCommand(decimal Weight, decimal Length, decimal Width, decimal Height, string SenderName, string ReceiverName, string ReceiverAddress)
        : ICommand<Unit>
    {
    }
}
