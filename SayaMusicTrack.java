public class Main {
    public static void main(String[] args) {
        try {
            SayaMusicTrack track = new SayaMusicTrack("Lagu Favorit");

            track.increasePlayCount(500000);
            track.increasePlayCount(600000); // ini akan error

            track.printTrackDetails();

        } catch (Exception e) {
            System.out.println("Error: " + e.getMessage());
        }
    }
}