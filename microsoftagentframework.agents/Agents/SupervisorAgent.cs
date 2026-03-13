public class SupervisorAgent
{
    private readonly MovieAgent _movieAgent;
    private readonly TheatreAgent _theatreAgent;
    private readonly SeatAgent _seatAgent;
    private readonly PaymentAgent _paymentAgent;

    public SupervisorAgent(
        MovieAgent movieAgent,
        TheatreAgent theatreAgent,
        SeatAgent seatAgent,
        PaymentAgent paymentAgent)
    {
        _movieAgent = movieAgent;
        _theatreAgent = theatreAgent;
        _seatAgent = seatAgent;
        _paymentAgent = paymentAgent;
    }

    public async Task<string> HandleRequest(string request)
    {
        var movie = await _movieAgent.FindMovie(request);

        var theatre = await _theatreAgent.FindTheatre(movie);

        var seat = await _seatAgent.ReserveSeat(theatre);

        var payment = await _paymentAgent.ProcessPayment(seat);

        return $"""
            Booking Confirmed

            Movie: {movie}
            Theatre: {theatre}
            Seat: {seat}
            Payment: {payment}
            """;
    }
}