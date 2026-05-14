namespace Assignment5
{
    public class ParticipantManager
    {
        private List<Participant> participants;

        public int Count => participants.Count;

        // Constructor
        public ParticipantManager()
        {
            participants = new List<Participant>();
        }

        public bool AddParticipant(Participant participant)
        {
            if (participant != null)
            {
                participants.Add(participant);
                return true;
            }
            return false;
        }

        // Method to return a participant at a specified index
        public Participant? GetParticipantAt(int index)
        {
            if (index >= 0 && index < participants.Count)
            {
                return participants[index];
            }
            return null;
        }

        // Method to change/update a participant at a specified index
        public bool ChangeParticipant(Participant participant, int index)
        {
            if (participant != null && index >= 0 && index < participants.Count)
            {
                participants[index] = participant;
                return true;
            }
            return false;
        }

        // Method to delete a participant at a specified index
        public bool DeleteParticipant(int index)
        {
            if (index >= 0 && index < participants.Count)
            {
                participants.RemoveAt(index);
                return true;
            }
            return false;
        }

        // Method to return the current number of participants
        public int GetParticipantCount()
        {
            return participants.Count;
        }

        // Method that returns an array of strings for display purposes
        public string[] GetParticipantsAsStrings()
        {
            string[] result = new string[participants.Count];
            for (int i = 0; i < participants.Count; i++)
            {
                result[i] = participants[i].ToString();
            }
            return result;
        }

        // Method that returns participant info for GUI display
        public object[] GetParticipantsInfo()
        {
            return GetParticipantsAsStrings().Cast<object>().ToArray();
        }
    }
}
